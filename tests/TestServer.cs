using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http.Features;
using System.Net;

// Exercise the full MVC pipeline without opening a port.
public sealed class TestServer:IServer
{
    public IFeatureCollection Features {get;}=new FeatureCollection();
    Func<IFeatureCollection,Task> process=null!;
    public Task StartAsync<T>(IHttpApplication<T> app,CancellationToken token) where T:notnull{
        process=async features=>{
            var context=app.CreateContext(features);
            try{await app.ProcessRequestAsync(context);await ((Response)features.Get<IHttpResponseFeature>()!).Start();}
            finally{app.DisposeContext(context,null);}
        };
        return Task.CompletedTask;
    }
    public Task StopAsync(CancellationToken token)=>Task.CompletedTask;
    public void Dispose(){}
    public HttpClient Client()=>new(new Handler(process)){BaseAddress=new Uri("http://localhost/Home/")};
    sealed class Response:HttpResponseFeature{
        readonly Stack<Func<Task>> callbacks=new();
        public override void OnStarting(Func<object,Task> callback,object state)=>callbacks.Push(()=>callback(state));
        public async Task Start(){while(callbacks.TryPop(out var cb))await cb();}
    }
    sealed class Handler(Func<IFeatureCollection,Task> run):HttpMessageHandler{
        readonly CookieContainer jar=new();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage msg,CancellationToken token){
            var url=msg.RequestUri!;
            var request=new HttpRequestFeature{Method=msg.Method.Method,Path=url.AbsolutePath,Scheme=url.Scheme,
                QueryString=url.Query,RawTarget=url.PathAndQuery,Protocol="HTTP/1.1"};
            request.Headers.Host=url.Host;
            request.Headers.Cookie=jar.GetCookieHeader(url);
            if(msg.Content!=null){
                var bytes=await msg.Content.ReadAsByteArrayAsync(token);
                request.Body=new MemoryStream(bytes);
                request.Headers.ContentType=msg.Content.Headers.ContentType?.ToString();
                request.Headers.ContentLength=bytes.Length;
            }
            using var stream=new MemoryStream();
            var response=new Response();
            var features=new FeatureCollection();
            features.Set<IHttpRequestFeature>(request);
            features.Set<IHttpResponseFeature>(response);
            features.Set<IHttpResponseBodyFeature>(new StreamResponseBodyFeature(stream));
            await run(features);
            
            foreach(var cookie in response.Headers.SetCookie)jar.SetCookies(url,cookie!);
            return new HttpResponseMessage((HttpStatusCode)response.StatusCode){Content=new ByteArrayContent(stream.ToArray())};
        }
    }
}

