using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;

sealed class MonitorPad:Control {
 bool[] b=new bool[18];byte[] a={128,128,128,128};int d=8;byte l,r;
 public MonitorPad(){DoubleBuffered=true;ResizeRedraw=true;TabStop=false;}
 public void UpdateState(bool[] keys,byte[] sticks,int direction,byte left,byte right){
 if(d==direction&&l==left&&r==right&&a.SequenceEqual(sticks)&&b.SequenceEqual(keys))return;
 b=keys;a=sticks;d=direction;l=left;r=right;Invalidate();}
 public void ResetPad()=>UpdateState(new bool[18],new byte[]{128,128,128,128},8,0,0);
 static Color C(int n)=>Color.FromArgb(n>>16,(n>>8)&255,n&255);
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 float scale=Math.Min(Width/640f,Height/330f);g.TranslateTransform((Width-scale*640)/2,(Height-scale*330)/2);g.ScaleTransform(scale,scale);
 Color dark=C(0x0a111f),edge=C(0x536683),on=C(0x58f5d0),ink=C(0xd7e6fa),shell=C(0x29374e);
 void box(float x,float y,float w,float h,float radius,Color fill,Color line){
 using var p=new GraphicsPath();float t=radius*2;p.AddArc(x,y,t,t,180,90);p.AddArc(x+w-t,y,t,t,270,90);p.AddArc(x+w-t,y+h-t,t,t,0,90);p.AddArc(x,y+h-t,t,t,90,90);p.CloseFigure();
 using var f=new SolidBrush(fill);using var pen=new Pen(line,1.3f);g.FillPath(f,p);g.DrawPath(pen,p);}
 void dot(float x,float y,float rad,Color fill,Color line){
 using var f=new SolidBrush(fill);using var p=new Pen(line,1.5f);g.FillEllipse(f,x-rad,y-rad,rad*2,rad*2);g.DrawEllipse(p,x-rad,y-rad,rad*2,rad*2);}
 void label(string s,float x,float y,float size,Color c){
 using var font=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel);using var brush=new SolidBrush(c);using var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};g.DrawString(s,font,brush,x,y,fmt);}
 for(int i=0;i<2;i++){
 int x=i==0?159:481;byte t=i==0?l:r;
 box(x-44,5,88,38,11,dark,t>0?on:edge);
 label((i==0?"L2":"R2")+"   "+Math.Round(t*100/255.0)+"%",x,18,13,t>0?on:ink);
 box(x-35,31,70,4,2,edge,edge);if(t>0)box(x-35,31,Math.Max(4,70*t/255f),4,2,on,on);
 bool pressed=b[4+i];box(x-51,47,102,42,12,pressed?on:shell,edge);label(i==0?"L1":"R1",x,59,13,pressed?dark:ink);}
 using var body=new GraphicsPath();
 body.AddBezier(157,71,94,71,81,142,61,248);body.AddBezier(61,248,43,333,110,347,144,289);
 body.AddBezier(144,289,184,223,173,257,226,257);body.AddBezier(226,257,270,257,263,225,287,225);
 body.AddLine(287,225,353,225);body.AddBezier(353,225,377,225,370,257,414,257);
 body.AddBezier(414,257,467,257,456,223,496,289);body.AddBezier(496,289,530,347,597,333,579,248);
 body.AddBezier(579,248,559,142,546,71,483,71);body.CloseFigure();
 using var grad=new LinearGradientBrush(new Point(0,71),new Point(0,330),C(0x41516b),C(0x192538));using var outline=new Pen(edge,2);g.FillPath(grad,body);g.DrawPath(outline,body);
 box(243,77,154,85,13,b[13]?on:dark,edge);
 if(!b[13])for(int y=90;y<156;y+=6)for(int x=253;x<392;x+=6)g.FillRectangle(Brushes.DarkSlateGray,x,y,1.3f,1.3f);
 box(265,73,110,4,2,b[13]?on:C(0x56a9ff),shell);
 for(int i=0;i<2;i++){int x=i==0?222:418;box(x-7,91,14,30,7,b[8+i]?on:dark,edge);label(i==0?"SHARE":"OPTIONS",x,82,8,ink);}
 for(int i=-3;i<=3;i++)dot(320+i*6,174,1.6f,dark,dark);
 dot(320,201,16,b[12]?on:dark,edge);label("PS",320,201,12,b[12]?dark:ink);
 dot(151,140,56,shell,edge);dot(489,140,56,shell,edge);
 int[] hues={0xff96dd,0x77baff,0xff817e,0x62ebc5};
 for(int i=0;i<4;i++){
 int x=489+new[]{-36,0,36,0}[i],y=140+new[]{0,36,0,-36}[i];
 dot(x,y,17,b[i]?on:dark,b[i]?on:edge);using var p=new Pen(b[i]?dark:C(hues[i]),2.4f);
 if(i==0)g.DrawRectangle(p,x-7,y-7,14,14);
 if(i==1){g.DrawLine(p,x-7,y-7,x+7,y+7);g.DrawLine(p,x-7,y+7,x+7,y-7);}
 if(i==2)g.DrawEllipse(p,x-8,y-8,16,16);
 if(i==3)g.DrawPolygon(p,new Point[]{new(x,y-9),new(x-9,y+6),new(x+9,y+6)});
 var saved=g.Save();g.TranslateTransform(151,140);g.RotateTransform(i*90);
 bool hit=d<8&&((d-i*2+8)%8 is 0 or 1 or 7);
 box(-13,-46,26,37,6,hit?on:dark,edge);using var f=new SolidBrush(hit?dark:ink);g.FillPolygon(f,new Point[]{new(0,-37),new(-6,-29),new(6,-29)});g.Restore(saved);}
 for(int i=0;i<2;i++){
 int x=i==0?226:414;float dx=(a[i*2]-127.5f)/127.5f,dy=(a[i*2+1]-127.5f)/127.5f;
 bool pressed=b[10+i];bool moving=Math.Abs(dx)>.005||Math.Abs(dy)>.005;
 dot(x,210,43,dark,moving?on:edge);
 float u=x+dx*16,v=210+dy*16;dot(u,v,24,pressed?on:shell,pressed||moving?on:edge);dot(u,v,19,pressed?on:C(0x1e2c40),pressed?dark:edge);
 label(i==0?"L3":"R3",u,v,12,pressed?dark:ink);
 label((i==0?"L":"R")+"    "+a[2*i]+"  /  "+a[2*i+1],x,278,14,moving?on:ink);}
 }
}

