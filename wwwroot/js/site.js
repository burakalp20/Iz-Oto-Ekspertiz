document.querySelectorAll("form[data-confirm]").forEach(form=>{
  form.addEventListener("submit",event=>{if(!confirm(form.dataset.confirm))event.preventDefault()});
});
const selection=document.querySelector("#selection");
document.querySelector("#booking")?.addEventListener("submit",event=>{
  for(const field of ["arac","paket","sube","tarih"])
    event.currentTarget.elements[field].value=selection.elements[field].value;
});
selection?.addEventListener("change",event=>{
  if(["arac","paket"].includes(event.target.name)){
    document.querySelector("#booking").elements[event.target.name].value=event.target.value;
  }else{
    document.querySelector("#booking button").disabled=true;
    selection.requestSubmit();
  }
});
document.querySelector("#print")?.addEventListener("click",()=>window.print());
document.querySelector("#pdf")?.addEventListener("click",()=>{
  const report=document.getElementById("report");
  const pages=[];
  let canvas,ctx,y;
  function page(){
    canvas=document.createElement("canvas");
    canvas.width=1240;canvas.height=1754;
    ctx=canvas.getContext("2d");
    ctx.fillStyle="white";ctx.fillRect(0,0,1240,1754);
    ctx.fillStyle="#102b30";ctx.fillRect(0,0,1240,148);
    ctx.fillStyle="white";ctx.font="bold 38px Arial";
    ctx.fillText(report.querySelector("h1").innerText,70,92);
    ctx.fillStyle="#416159";ctx.font="22px Arial";
    ctx.fillText("İZ OTO EKSPERTİZ    /    "+(pages.length+1),70,1690);
    y=205;pages.push(canvas);
  }
  page();
  function line(value,heading=false){
    const font=heading?"bold 30px Arial":"26px Arial";
    ctx.font=font;
    let s="";
    function draw(){
      if(y>1600)page();
      ctx.font=font;ctx.fillStyle=heading?"#11614f":"#102b30";
      ctx.fillText(s,70,y);y+=40;s="";
    }
    for(const w of value.trim().split(/\s+/)){
      if(ctx.measureText(s+w).width>1080)draw();
      for(const c of w){
        if(ctx.measureText(s+c).width>1080)draw();
        s+=c;
      }
      s+=" ";
    }
    if(s.trim())draw();
  }
  line(report.querySelector(".tag").innerText);
  for(const part of report.querySelectorAll("article,.check")){
    y+=16;
    if(y>1510)page();
    if(part.matches(".check")){
      line(part.children[0].innerText+"  /  "+part.children[1].innerText,true);
      line(part.children[2].innerText);
    }else part.innerText.split("\n").filter(Boolean).forEach((s,i)=>line(s,i===0));
  }
  // A4 pages with one JPEG per page to preserve the browser's Turkish glyphs.
  const objects=["<< /Type /Catalog /Pages 2 0 R >>",
    "<< /Type /Pages /Count "+pages.length+" /Kids ["+pages.map((_,i)=>(3+i*3)+" 0 R").join(" ")+"] >>"];
  pages.forEach((c,i)=>{
    const jpeg=atob(c.toDataURL("image/jpeg",.94).split(",")[1]);
    const stream="q 595 0 0 842 0 0 cm /I Do Q\n";
    objects.push("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /XObject << /I "+(4+i*3)+" 0 R >> >> /Contents "+(5+i*3)+" 0 R >>",
      "<< /Type /XObject /Subtype /Image /Width 1240 /Height 1754 /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length "+jpeg.length+" >>\nstream\n"+jpeg+"\nendstream",
      "<< /Length "+stream.length+" >>\nstream\n"+stream+"endstream");
  });
  let pdf="%PDF-1.4\n",xref="xref\n0 "+(objects.length+1)+"\n0000000000 65535 f \n";
  objects.forEach((obj,i)=>{
    xref+=String(pdf.length).padStart(10,"0")+" 00000 n \n";
    pdf+=(i+1)+" 0 obj\n"+obj+"\nendobj\n";
  });
  pdf+=xref+"trailer\n<< /Size "+(objects.length+1)+" /Root 1 0 R >>\nstartxref\n"+pdf.length+"\n%%EOF";
  const a=document.createElement("a");
  a.href=URL.createObjectURL(new Blob([Uint8Array.from(pdf,c=>c.charCodeAt(0))],{type:"application/pdf"}));
  a.download="Iz-Ekspertiz-"+report.dataset.id+".pdf";a.click();
  setTimeout(()=>URL.revokeObjectURL(a.href),30000);
});

