using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using SharpDX.DirectInput;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.DualShock4;
using D=Nefarius.ViGEm.Client.Targets.DualShock4.DualShock4DPadDirection;
using A=Nefarius.ViGEm.Client.Targets.DualShock4.DualShock4Axis;
class Puente:Form {
 [StructLayout(LayoutKind.Sequential)] struct X {public uint packet; public ushort keys; public byte l,r; public short x,y,u,v;}
 [DllImport("xinput1_4.dll")] static extern int XInputGetState(int i,out X s);
 record Input(string Name,int Slot,Guid Id){public override string ToString()=>Name;}
 DirectInput di=new(); Joystick joy; ViGEmClient client; IDualShock4Controller pad;
 ComboBox list=new(),profile=new(); Label status=new(),live=new(); Button start=new();
 NumericUpDown[] map=new NumericUpDown[18]; ComboBox[] axes=new ComboBox[4];
 string[] names="□ Cuadrado|× Cruz|○ Círculo|△ Triángulo|L1|R1|L2|R2|Select → Share|Start → Options|L3|R3|PS|Clic táctil|Arriba|Derecha|Abajo|Izquierda".Split('|');
 MonitorPad view=new(); Timer timer=new(){Interval=8}; int frame; bool usb;
 T Put<T>(T c,string t,int x,int y,int w,int h=32) where T:Control{
 c.Text=t;c.SetBounds(x,y,w,h);Controls.Add(c);
 if(c is ComboBox b)b.DropDownStyle=ComboBoxStyle.DropDownList;
 if(c is Button p){p.FlatStyle=FlatStyle.Flat;p.BackColor=Color.FromArgb(40,81,156);p.FlatAppearance.BorderSize=0;}
 return c;}
 Button Btn(string t,int x,int y,int w,Action a){var b=Put(new Button(),t,x,y,w);b.Click+=(_,_)=>a();return b;}
 Puente(){
 Text="Puente 0.3  •  PS3 a PS4";Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(17,26,44);ForeColor=Color.White;ClientSize=new Size(690,610);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 Put(new Label(),"Puente   /   DualShock 4",22,16,460,41).Font=new Font("Segoe UI",18,FontStyle.Bold);
 Put(list,"",24,68,480);Btn("Buscar mandos",516,65,150,Scan);
 Put(status,"",24,110,646,48).ForeColor=Color.Aquamarine;
 Put(live,"",24,160,646,64);
 Put(profile,"",24,226,308);profile.Items.AddRange(new[]{"Genérico USB / Bluetooth","PS3 clásico (DirectInput)"});
 profile.SelectedIndexChanged+=(_,_)=>Preset();
 Btn("Guardar ajuste",350,224,150,SaveMap);
 Btn("Panel de juegos",514,224,152,()=>System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("joy.cpl"){UseShellExecute=true}));
 for(int i=0;i<18;i++){int x=24+i%3*218,y=270+i/3*33;Put(new Label(),names[i],x,y,145);map[i]=Put(new NumericUpDown(),"",x+146,y,60);map[i].Maximum=128;}
 for(int i=0;i<4;i++){int x=24+i*162;Put(new Label(),new[]{"Izquierdo X","Izquierdo Y","Derecho X","Derecho Y"}[i],x,476,140);axes[i]=Put(new ComboBox(),"",x,500,140);axes[i].Items.AddRange("X Y Z Rx Ry Rz".Split(' '));}
 var settings=Controls.Cast<Control>().Skip(5).ToArray();
 Put(view,"",24,164,642,373);
 var config=Btn("Asignación",500,14,166,()=>{bool open=view.Visible;view.Visible=!open;foreach(var c in settings)c.Visible=open;live.Visible=open;((Button)Controls.Find("config",true)[0]).Text=open?"Ver mando":"Asignación";});
 config.Name="config";config.BringToFront();live.Visible=false;foreach(var c in settings)c.Visible=false;
 Put(new Label(),"Vista en vivo   •   Verde indica una pulsación o movimiento.",24,551,411,54).ForeColor=Color.Aquamarine;

 start=Btn("Activar PS4",452,551,214,Toggle);
 profile.SelectedIndex=0;list.SelectedIndexChanged+=(_,_)=>SelectPad();timer.Tick+=(_,_)=>Poll();FormClosing+=(_,_)=>{Release();di.Dispose();};Scan();timer.Start();
 }
 void Preset(){bool ps=profile.SelectedIndex==1;int[] m=ps?new[]{16,15,14,13,11,12,9,10,1,4,2,3,17,0,5,6,7,8}:new[]{1,2,3,4,5,6,7,8,9,10,11,12,13,0,0,0,0,0};for(int i=0;i<18;i++)map[i].Value=m[i];for(int i=0;i<4;i++)axes[i].SelectedIndex=new[]{0,1,2,5}[i];}
 Input current=>list.SelectedItem as Input;
 string product=""; bool classic=>product.StartsWith("PLAYSTATION(R)3",StringComparison.OrdinalIgnoreCase); string path=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PuentePS4",current.Id+(classic?"-DS3":"")+".txt");
 void SaveMap(){if(joy==null)return;try{Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllLines(path,map.Select(m=>m.Value.ToString()).Concat(axes.Select(a=>a.SelectedIndex.ToString())));status.Text="Ajuste guardado para este mando.";}catch(Exception e){status.Text=e.Message;}}
 void Stop(){try{pad?.Disconnect();}catch{}pad=null;client?.Dispose();client=null;start.Text="Activar PS4";list.Enabled=true;}
 void Release(){view.ResetPad();Stop();joy?.Dispose();joy=null;live.Text="";start.Enabled=false;}
 void Scan(){Release();list.Items.Clear();status.Text="Sin mando. Comprueba el cable de datos, pulsa PS y vuelve a buscar.";
 for(int i=0;i<4;i++)if(XInputGetState(i,out _)==0)list.Items.Add(new Input("XInput   •   Jugador "+(i+1),i,Guid.Empty));
 foreach(var d in di.GetDevices(DeviceClass.GameControl,DeviceEnumerationFlags.AttachedOnly))list.Items.Add(new Input("DirectInput   •   "+d.ProductName,-1,d.InstanceGuid));
 if(list.Items.Count>0)list.SelectedIndex=0;else EnableMap(false);}
 void EnableMap(bool b){profile.Enabled=b;foreach(var m in map)m.Enabled=b;foreach(var a in axes)a.Enabled=b;}
 void SelectPad(){Release();usb=false;product="";if(current==null)return;EnableMap(current.Slot<0);
 try{if(current.Slot<0){joy=new Joystick(di,current.Id);joy.SetCooperativeLevel(Handle,CooperativeLevel.Background|CooperativeLevel.NonExclusive);joy.Acquire();product=UsbPs3.Product(joy.Properties.InterfacePath);profile.SelectedIndex=0;if(joy.Capabilities.ButtonCount==19&&joy.Capabilities.PovCount==0){profile.SelectedIndex=1;try{usb=UsbPs3.Activate(joy.Properties.InterfacePath);}catch{usb=false;}}Preset();
 if(File.Exists(path)){var n=File.ReadAllLines(path).Select(int.Parse).ToArray();for(int i=0;i<18;i++)map[i].Value=n[i];for(int i=0;i<4;i++)axes[i].SelectedIndex=n[18+i];}}
 start.Enabled=true;status.Text=(product.Length>0?product:current.Name)+"   •   Comprueba los botones antes de activar PS4.";}catch(Exception e){Release();status.Text=e.Message;}}
 void Toggle(){if(pad!=null){Stop();status.Text="Salida PS4 apagada.";return;}
 try{client=new ViGEmClient();pad=client.CreateDualShock4Controller();pad.AutoSubmitReport=false;pad.Connect();list.Enabled=false;start.Text="Desactivar PS4";status.Text="DualShock 4 virtual conectado. Mantén Puente abierto.";}catch(Exception e){Stop();status.Text="Revisa ViGEmBus. "+e.Message;}}
 static int Dir(bool up,bool right,bool down,bool left){int x=(right?1:0)-(left?1:0),y=(down?1:0)-(up?1:0);return x==0&&y==0?8:((int)Math.Round(Math.Atan2(x,-y)*4/Math.PI)+8)%8;}
 static D[] directions={D.North,D.Northeast,D.East,D.Southeast,D.South,D.Southwest,D.West,D.Northwest,D.None}; static ushort Pack(bool[] b,int dir){int v=dir;for(int i=0;i<12;i++)if(b[i])v|=16<<i;return (ushort)v;}
 static byte Stick(int x)=>(byte)((x+32768)>>8);
 static int[] masks={16384,4096,8192,32768,256,512,0,0,32,16,64,128,0,0,1,8,2,4};
 void Poll(){if(!start.Enabled)return;try{
 bool[] b=new bool[18];byte[] a=new byte[4];byte l,r;int dir=8;string raw="";bool show=frame++%5==0;
 if(joy==null){if(XInputGetState(current.Slot,out X s)!=0)throw new Exception("Mando desconectado.");
 for(int i=0;i<18;i++)b[i]=(s.keys&masks[i])!=0;l=s.l;r=s.r;b[6]=l>30;b[7]=r>30;a=new[]{Stick(s.x),Stick(~s.y),Stick(s.u),Stick(~s.v)};}
 else{joy.Poll();var s=joy.GetCurrentState();int[] v={s.X,s.Y,s.Z,s.RotationX,s.RotationY,s.RotationZ};
 for(int i=0;i<4;i++)a[i]=(byte)(Math.Clamp(v[axes[i].SelectedIndex],0,65535)>>8);
 for(int i=0;i<18;i++){int k=(int)map[i].Value-1;b[i]=k>=0&&k<s.Buttons.Length&&s.Buttons[k];}
 l=(byte)(b[6]?255:0);r=(byte)(b[7]?255:0);int p=s.PointOfViewControllers.FirstOrDefault(-1);if(p>=0&&p<36000)dir=((p+2250)/4500)%8;
 if(show)raw="   Nº "+string.Join(",",Enumerable.Range(0,s.Buttons.Length).Where(i=>s.Buttons[i]).Select(i=>i+1));}
 if(dir==8)dir=Dir(b[14],b[15],b[16],b[17]);
 view.UpdateState(b,a,dir,l,r);if(show)live.Text="Ejes   "+string.Join("   ",a)+"     L2 / R2   "+l+" / "+r+"     POV   "+(dir==8?"–":dir)+raw+"\n"+string.Join("   ",names.Take(14).Where((_,i)=>b[i]));
 if(pad==null)return;pad.SetButtonsFull(Pack(b,dir));pad.SetDPadDirection(directions[dir]);pad.SetSpecialButtonsFull((byte)((b[12]?1:0)|(b[13]?2:0)));
 pad.SetAxisValue(A.LeftThumbX,a[0]);pad.SetAxisValue(A.LeftThumbY,a[1]);pad.SetAxisValue(A.RightThumbX,a[2]);pad.SetAxisValue(A.RightThumbY,a[3]);pad.SetSliderValue(DualShock4Slider.LeftTrigger,l);pad.SetSliderValue(DualShock4Slider.RightTrigger,r);pad.SubmitReport();
 }catch(Exception e){Release();status.Text=e.Message+" Vuelve a buscar el mando.";}}
 static int Loopback(bool real){
 using var f=new Puente();
 if(!f.start.Enabled)throw new Exception(f.status.Text);
 var ids=f.di.GetDevices(DeviceClass.GameControl,DeviceEnumerationFlags.AttachedOnly).Select(x=>x.InstanceGuid).ToArray();
 try{
 f.Toggle();if(f.pad==null)throw new Exception(f.status.Text);
 f.Poll();
 for(int n=0;n<30;n++){System.Threading.Thread.Sleep(150);
 var dev=f.di.GetDevices(DeviceClass.GameControl,DeviceEnumerationFlags.AttachedOnly).FirstOrDefault(x=>!ids.Contains(x.InstanceGuid)&&x.ProductGuid.ToString().StartsWith("05c4054c"));
 if(dev==null)continue;
 using var j=new Joystick(f.di,dev.InstanceGuid);j.SetCooperativeLevel(f.Handle,CooperativeLevel.Background|CooperativeLevel.NonExclusive);j.Acquire();
 if(real){int changes=0,matched=0,buttons=0;string prev="";var until=DateTime.UtcNow.AddSeconds(25);while(DateTime.UtcNow<until){f.Poll();System.Threading.Thread.Sleep(12);j.Poll();var t=j.GetCurrentState();var raw=f.joy.GetCurrentState();string now=t.X+" "+t.Y+" "+t.Z+" "+t.RotationZ+" "+string.Join(",",Enumerable.Range(0,14).Where(k=>t.Buttons[k]));if(now!=prev){changes++;prev=now;File.AppendAllText("flow.txt",now+Environment.NewLine);}if(Math.Abs(raw.X-32767)>7000&&Math.Abs(t.X-raw.X)<1200)matched++;if(t.Buttons[1]&&raw.Buttons[14])buttons++;}File.WriteAllText("flowresult.txt",$"{changes} changes {matched} X {buttons} Cross");return 0;}string log=dev.ProductName;bool ok=true;
 foreach(bool down in new[]{false,true,false}){
 f.pad.SetButtonState(DualShock4Button.Cross,down);f.pad.SetAxisValue(A.LeftThumbX,down?(byte)225:(byte)128);f.pad.SubmitReport();
 System.Threading.Thread.Sleep(150);j.Poll();var s=j.GetCurrentState();log+=" "+s.Buttons[1]+"/"+s.X;ok&=s.Buttons[1]==down&&Math.Abs(s.X-(down?225:128)*257)<500;}
 File.WriteAllText("virtual.txt",log);return ok?0:2;}
 throw new Exception("No aparece DS4");
 }finally{f.Release();}
 }
 [STAThread] static int Main(string[] args){Application.EnableVisualStyles();if(args.Contains("--preview")){using var f=new Puente();f.Show();f.timer.Stop();var toggle=(Button)f.Controls.Find("config",true)[0];toggle.PerformClick();if(!f.profile.Visible||f.view.Visible)return 4;toggle.PerformClick();if(!f.view.Visible||f.profile.Visible)return 5;f.status.Text="Ejemplo de movimientos y pulsaciones simultáneas";var k=new bool[18];k[1]=k[4]=true;f.view.UpdateState(k,new byte[]{0,208,127,127},1,0,192);using var img=new Bitmap(f.Width,f.Height);f.DrawToBitmap(img,new Rectangle(Point.Empty,img.Size));img.Save("preview.png");return 0;}if(args.Contains("--virtual")){try{return Loopback(args.Contains("--real"));}catch(Exception e){File.WriteAllText("virtual.txt",e.ToString());return 3;}}if(args.Contains("--test")){var b=new bool[18];b[1]=true;using var f=new Puente();f.Poll();File.WriteAllText("test.txt",f.status.Text+" "+f.list.Items.Count+" "+f.current+" F2="+f.usb+" "+f.live.Text+" "+f.joy?.Properties.InterfacePath);return Enumerable.Range(0,12).All(i=>{var keys=new bool[18];keys[i]=true;return Pack(keys,8)==(8|(16<<i));})&&Pack(b,8)==40&&Dir(true,true,false,false)==1&&Stick(0)==128&&Stick(-32768)==0&&Stick(32767)==255&&Dir(false,false,false,false)==8?0:1;}Application.Run(new Puente());return 0;}
}







