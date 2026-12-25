using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
public class OfflineIcons {
 const string ink="64371F",honey="FFBF32",milk="FFF9EB",red="EA5440",green="76B838",cream="FFE8A5",blue="68C6D6";
 static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
 static Pen PenA(string hex,float w){return new Pen(C(hex),w){LineJoin=LineJoin.Round, StartCap=LineCap.Round,EndCap=LineCap.Round};}
 static void E(Graphics g,string h,float x,float y,float w,float z,float stroke=3){using(var b=new SolidBrush(C(h)))g.FillEllipse(b,x,y,w,z); if(stroke>0)using(var p=PenA(ink,stroke))g.DrawEllipse(p,x,y,w,z);}
 static PointF[] Arr(float[] a){var v=new PointF[a.Length/2];for(int i=0;i<v.Length;i++)v[i]=new PointF(a[2*i],a[2*i+1]);return v;}
 static void L(Graphics g,string hex,float width,params float[] coords){using(var p=PenA(hex,width))g.DrawLines(p,Arr(coords));}
 static void P(Graphics g,string hex,params float[] coords){var v=Arr(coords);using(var b=new SolidBrush(C(hex)))g.FillPolygon(b,v); using(var p=PenA(ink,3))g.DrawPolygon(p,v);}
 static void leaf(Graphics g){P(g,"5BA234",50,41,25,28,20,10,41,17,54,32,68,15,88,16,76,34);L(g,"B7DD47",4,34,20,48,34);}
 static bool Barn(Graphics g,int id){
 if(id>=201&&id<=215){
 E(g,"9ACA52",7,73,85,20);
 if(id==202){for(int i=0;i<4;i++)E(g,honey,30-i*6,11+15*i,40+12*i,27);E(g,ink,31,58,19,23);}
 else{
 P(g,"BB7138",12,44,72,32,90,43,90,76,70,90,12,79);
 P(g,"FFD67F",12,44,40,18,70,42,70,88,12,79);
 P(g,id==203?blue:id==204?"FF9999":red,5,44,36,9,64,12,96,44,70,48,40,24,13,51);
 P(g,ink,24,80,24,57,49,57,49,83);E(g,cream,32,32,16,15);
 if(id==206){E(g,"DE9738",14,45,68,29);for(int i=0;i<3;i++)L(g,cream,5,30+15*i,51,35+15*i,60);return true;}}
 if(id<=204){var st=g.Save();g.TranslateTransform(43,42);g.ScaleTransform(.56f,.56f);Barn(g,id+99);g.Restore(st);}return true;}
 if(id==301){E(g,"D7F2F1",15,11,38,40);E(g,"D7F2F1",47,9,34,44);E(g,honey,12,33,73,50);L(g,ink,9,35,38,31,56,35,77);E(g,honey,43,28,49,53);E(g,ink,54,48,6,9);E(g,ink,75,48,6,9);return true;}
 if(id<300||id>303)return false;
 bool hen=id==300,cow=id==302;
 if(hen){E(g,red,29,10,20,28);E(g,red,42,5,20,32);E(g,red,55,13,18,24);}
 else{E(g,cow?ink:"FFAC99",5,22,29,26);E(g,cow?ink:"FFAC99",66,22,29,26);}
 E(g,hen||cow?milk:"FFA594",13,23,74,65);
 if(cow)E(g,"A96A43",20,30,29,31);
 E(g,ink,31,43,7,11);E(g,ink,62,43,7,11);
 if(hen)P(g,honey,35,60,50,54,65,60,50,72);
 else{E(g,cow?"FFA89D":"FF897E",26,56,48,28);E(g,ink,37,65,5,8);E(g,ink,58,65,5,8);}return true;
 }
 static void Fill(Graphics g,string h,params float[] pts){using(var b=new SolidBrush(C(h)))g.FillPolygon(b,Arr(pts));}
 static void Star(Graphics g,float x,float y,float r,string fill){
 var v=new float[20];
 for(int i=0;i<10;i++){
 double t=Math.PI*i/5-Math.PI/2,d=i%2==0?r:r*.51;
 v[2*i]=x+(float)(d*Math.Cos(t));v[2*i+1]=y+(float)(d*Math.Sin(t));}
 P(g,fill,v);L(g,milk,3,x-.51f*r,y-.17f*r,x-.16f*r,y-.22f*r,x,y-.58f*r);
 }
 static void Boulder(Graphics g,int id){
 // Cool shadows, a lighter chipped face and grass at the foot of the stone.
 E(g,"669045",6,69,89,20,0);
 P(g,"777D8D",8,67,21,33,43,16,67,19,84,39,92,70,72,81,30,81);
 Fill(g,"A3AAB6",10,66,22,34,44,18,66,21,69,40,56,67,31,79);
 Fill(g,"D7DAD7",22,34,44,18,66,21,62,30,42,41);
 Fill(g,"8A919D",42,42,62,31,81,40,65,47,55,65,32,76);
 Fill(g,"606778",56,78,69,50,82,42,90,69,72,79);
 L(g,"F1F0DE",3,31,31,45,21,55,22);
 L(g,"626478",3,25,44,30,51,26,56);
 if(id!=405){
 string jewel=id==1851?"D6DDE8":id==1853?"72E2FA":id==2215?red:id==2216?green:"FFCF33";
 Star(g,53,47,28,jewel);}
 P(g,"999FAA",7,78,13,65,24,62,34,74,30,83,15,84);
 Fill(g,"CED2D2",11,75,15,67,23,64,28,71);
 Fill(g,"85BA39",65,85,60,75,71,80,73,68,77,78,89,72,81,85);
 }
 static bool Produce(Graphics g,int id){
 if(id==1){
 P(g,green,12,49,33,61,45,90,21,87);
 E(g,"E89819",26,6,51,79);
 for(int j=0;j<5;j++)for(int i=0;i<3;i++)E(g,i==0?cream:"FFDE4B",32+13*i,11+13*j,13,15,1.6f);
 P(g,"80B536",23,91,39,70,61,56,89,26,84,61,66,82,42,94);
 L(g,"B8E158",4,41,84,68,65,79,48);return true;}
 if(id==100||id==101||id==102||id==407||id==408||id==409){
 E(g,"6D9636",27,84,47,11,0);
 P(g,"A96739",32,91,42,78,45,40,56,38,58,77,70,91,54,89,49,94,44,89);
 L(g,"E79F5E",3,47,79,49,62);
 if(id==408){for(int i=0;i<3;i++)P(g,i==2?"86C845":"559842",11+i*7,64-i*16,50,22-i*8,89-i*7,64-i*16,50,73-i*16);}
 else{
 string front=id==409?"A8CD42":"86BE3C";
 E(g,"519134",9,25,82,48);E(g,front,24,4,54,57);
 E(g,front,8,25,41,37);E(g,front,54,20,38,39);
 E(g,front,19,22,62,34,0);E(g,"C7EB61",33,12,23,11,0);
 if(id==101){E(g,red,18,36,15,16);E(g,red,46,47,15,16);E(g,red,66,26,15,16);}
 if(id==100){for(int k=0;k<2;k++)P(g,"FFD039",29,35+k*9,47,40+k*9,69,29+k*9,63,45+k*9,44,52+k*9,31,48+k*9);}
 if(id==102){E(g,"B05B2D",21,31,14,25);E(g,"C37336",58,38,16,24);}
 }return true;}
 if(id==405||id==410||id==892||(id>=1851&&id<=1853)||id==2215||id==2216){Boulder(g,id);return true;}
 if(id==403||id==404){
 L(g,ink,15,23,88,69,12);L(g,"C98042",9,23,88,69,12);L(g,"F6BC6E",3,24,82,41,54);
 if(id==403){P(g,"96AFBF",51,12,76,25,64,41,36,57,17,45,11,29);Fill(g,"EBF4F0",14,31,30,35,44,50,36,55,19,44);}
 else{P(g,"A5C1D2",14,14,46,10,70,21,87,43,92,68,73,47,52,30,33,19);L(g,milk,3,34,14,49,15,66,23);}
 return true;}
 return false;}
 static bool Kitchen(Graphics g,int id){
 switch(id){
 case 506: case 527:
 E(g,id==506?"EF978C":"B84D33",10,15,77,70);
 E(g,"FFD8B7",11,24,63,64);E(g,"F28B79",16,30,52,53,0);E(g,cream,28,45,22,20);
 L(g,milk,4,54,42,61,55,56,65);return true;
 case 507:case 508:case 509:case 510:
 string tie=new string[]{red,honey,blue,"EF84A1"}[id-507];
 P(g,"ECC275",10,77,14,58,34,30,23,10,76,10,65,30,86,58,90,77,75,91,25,91);
 E(g,cream,18,41,57,42,0);
 L(g,ink,11,33,31,67,31);L(g,tie,7,33,31,67,31);
 var st=g.Save();g.TranslateTransform(23,35);g.ScaleTransform(.54f,.54f);Barn(g,id-207);g.Restore(st);return true;
 case 512:
 P(g,"B95524",14,43,8,29,16,15,54,7,84,18,94,37,85,77,34,92,11,79);
 P(g,"FAD485",18,42,12,30,20,19,54,12,82,21,88,33,82,41,80,70,35,82,18,73);
 E(g,"EE8B10",23,27,52,29,0);L(g,"EE8B10",8,37,46,37,69);L(g,"EE8B10",7,60,40,61,57);
 P(g,"FFF593",35,30,55,22,68,31,50,39);return true;
 case 513:
 E(g,"BE662B",9,11,81,79);E(g,"EAA64A",11,9,76,73);
 E(g,"F9CB74",18,15,57,48,0);
 foreach(var p in Arr(new float[]{23,34,44,21,60,39,35,48,54,64,21,62,69,54}))E(g,"804023",p.X,p.Y,9,9,2);
 return true;
 case 514:case 539:case 544:case 552:
 E(g,"D6EEFA",4,29,92,60);E(g,"E3F3F0",4,19,92,51);
 E(g,id==544?"BA5322":id==552?"DFA561":"FFCB4B",10,24,80,39);
 E(g,id==539?cream:green,19,37,16,10,0);E(g,cream,42,30,18,12,0);E(g,id==539?cream:red,59,41,16,12,0);
 L(g,milk,4,21,66,33,73,50,77);return true;
 case 515:
 P(g,"F8BF2E",14,31,44,11,84,24,32,91);
 L(g,ink,18,12,30,28,20,47,15,69,16,85,23);L(g,"DA822B",12,12,30,28,20,47,15,69,16,85,23);
 E(g,red,29,29,20,18);E(g,red,49,37,13,14);E(g,red,30,54,13,14);return true;
 case 516:
 E(g,"BD5B1C",6,17,88,68);E(g,"F7AA4A",9,18,80,53,0);
 L(g,cream,5,20,42,27,32,35,29);
 for(int j=0;j<5;j++)E(g,"702D18",39+j*5,31+j%2*8,4,5,0);return true;
 case 517: case 547: case 548: case 549: case 550:
 string flavor=id==548?"FF9CA4":id==549?"BD6F47":id==550?"8BE4EA":milk;
 P(g,id==517?blue:"EFB155",13,45,87,45,70,90,30,90);
 E(g,flavor,10,32,80,30);E(g,flavor,20,19,61,27);E(g,flavor,33,8,34,25);
 L(g,milk,4,28,66,32,80);return true;
 case 518: case 519:
 P(g,"E99E21",8,48,65,14,91,35,91,71,37,89,8,75);
 P(g,"FFE26A",8,48,65,14,91,35,36,61);
 P(g,"FAC342",36,61,91,35,91,71,36,89);
 if(id==519){E(g,"C78421",33,36,15,8,0);E(g,"CE8025",48,62,13,14,0);E(g,"CE8025",72,48,11,11,0);E(g,"CE8025",57,23,11,7,0);}
 else{L(g,milk,4,23,48,64,23,75,30);L(g,cream,4,42,64,85,44);}
 return true;
 case 520:
 for(int i=0;i<5;i++){int x=13+18*i,y=10+8*(i%2);L(g,ink,16,x,y,x*.55f+22,76);L(g,honey,11,x,y,x*.55f+22,76);}
 P(g,red,12,43,49,54,88,43,75,90,25,90);Star(g,50,70,15,cream);return true;
 case 521:
 E(g,"D88635",5,17,90,70);E(g,"F99192",6,11,87,65);E(g,"BA652F",33,31,34,26);E(g,milk,36,39,28,17);
 L(g,milk,5,20,33,26,28);L(g,cream,5,42,19,47,24);L(g,blue,5,72,28,78,32);L(g,cream,5,30,60,39,63);L(g,milk,5,67,57,73,52);return true;
 case 529:
 for(int j=0;j<3;j++){E(g,"C27429",7,45-15*j,86,42);E(g,"F9C469",9,39-15*j,82,41);}
 E(g,"D8871B",21,18,56,23,0);L(g,"D8871B",8,31,32,33,64);P(g,"FFEE8A",35,29,54,18,69,26,50,37);return true;
 default:return false;
 }}
 static void Icon(Graphics g,int id,string label){
 if(Produce(g,id)||Kitchen(g,id))return;
 if(Barn(g,id))return;
 if(id==200){
 P(g,"8E4822",1,47,50,1,99,47,99,55,50,99,1,55);
 P(g,"CB8045",1,47,50,1,99,47,50,93);
 for(int i=0;i<5;i++){L(g,"9F572B",6,11+i*9,49+i*8,51+i*9,12+i*8);L(g,"F2AB5B",3,13+i*9,48+i*8,51+i*9,13+i*8);}
 return;}
 if(id==0||id==8){P(g,green,20,92,8,44,31,57,42,86,52,64,90,49,67,82); L(g,ink,6,26,92,75,14);
 for(int i=0;i<4;i++){E(g,id==8?milk:honey,24+10*i,39-10*i,18,27,2);E(g,id==8?cream:"FFAE18",42+10*i,57-10*i,25,16,2);} E(g,cream,70,4,17,21,2); return;}
 if(id==3){leaf(g);P(g,"FF8C21",20,94,33,39,51,25,76,34,78,54);L(g,cream,5,43,41,55,48);return;}
 if(id==2||id==7||id==9){for(int i=0;i<6;i++)E(g,id==2?"F488AD":id==9?"A53932":green,(float)(30+Math.Cos(i*1.05)*22),(float)(30+Math.Sin(i*1.05)*22),40,40);E(g,id==2?honey:id==9?"C75D56":"92CD48",32,32,38,38);return;}
 if(id==4||id==5||id==6||id==501||id==502){E(g,id==4?"DC9B52":id==502?"AF6039":red,12,23,75,68);if(id==6||id==4)for(int i=0;i<5;i++)E(g,id==4?ink:cream,20+13*i,46+16*(i%2),4,6,0);if(id!=4)leaf(g);E(g,milk,23,35,12,8,0);return;}
 if(id==401){E(g,"DB8218",6,8,88,85);E(g,"FFDA42",7,6,84,79);E(g,honey,16,14,66,62,2);L(g,cream,10,24,51,68,37);return;}
 if(id==400){P(g,"E63857",5,38,26,14,74,14,95,38,50,89);L(g,"FF96A0",6,14,37,82,37);return;}
 if(id==500){P(g,honey,10,50,37,63,66,54,84,15,90,34,84,65,56,83,27,77);return;}
 if(id==503){E(g,"F2BE80",6,4,88,92);E(g,milk,10,6,79,82,0);E(g,"FFFFFF",21,22,13,25,0);return;}
 if(id==504||id==505){E(g,id==504?honey:milk,15,31,70,63);P(g,blue,30,34,28,9,72,9,70,34);E(g,cream,30,45,40,30);return;}
 if(id==511){E(g,"CA702D",4,17,92,72);E(g,"F2AF47",7,17,86,63,0);for(int i=0;i<3;i++)L(g,cream,8,23+i*20,30,31+i*20,47);return;}
 if(id==-2){P(g,"CF9050",7,16,93,16,93,85,7,85);L(g,"875731",6,13,23,88,78);L(g,"875731",6,13,78,88,23);return;}
 string[] colors={ "FFBA48","71BF93","F08975","8FCADF","F0A5B8","DFAD66" };
 E(g,colors[Math.Abs(id)%6],5,6,90,88,4);E(g,cream,11,10,77,75,0);
 var f=new Font(FontFamily.GenericSansSerif, label.Length>3?24:31,FontStyle.Bold,GraphicsUnit.Pixel);
 using(f)using(var br=new SolidBrush(C(ink)))using(var sf=new StringFormat()){sf.Alignment=StringAlignment.Center;sf.LineAlignment=StringAlignment.Center;g.DrawString(label,f,br,new RectangleF(0,0,100,96),sf);}
 }
 public static void Main(string[] args){
 using(var bmp=new Bitmap(2048,2048,PixelFormat.Format32bppArgb))
 using(var g=Graphics.FromImage(bmp)){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 foreach(string line in File.ReadAllLines(args[0])){
 var v=line.Split(' ');int id=int.Parse(v[0]);var st=g.Save();
 g.TranslateTransform(int.Parse(v[1]),int.Parse(v[2]));g.ScaleTransform(int.Parse(v[3])/100f,int.Parse(v[4])/100f);
 Icon(g,id,v[5]);g.Restore(st);}
 bmp.Save(args[1],ImageFormat.Png);
 }}}

