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
 default:return false;
 }}
 // Dynamic atlas IDs are ItemListParam.m_ObjectId, not the ItemList enum.
 // Each 100-unit drawing is fitted to its original trimmed sprite by ex2D.
 const string wheat="FFF0B3", toasted="C06223", dough="EB973E", yellow="FFDB4D",
   leafGreen="62AB34", berry="EF3749", blush="FF9EB2", grape="8F3D54",
   cocoa="723527", caramel="B6541C", paleBlue="D7F6FA", rose="F1796D";
 static void Soft(Graphics g,string top,string bottom,params float[] xy){
   using(var path=new GraphicsPath()){
     path.AddClosedCurve(Arr(xy),.42f);
     using(var b=new LinearGradientBrush(path.GetBounds(),C(top),C(bottom),90f))g.FillPath(b,path);
     using(var p=PenA(ink,3.6f))g.DrawPath(p,path);
   }
 }
 static void Swoop(Graphics g,string h,float w,params float[] xy){
   using(var p=PenA(h,w))g.DrawCurve(p,Arr(xy));
 }
 static void Stroke(Graphics g,string h,float w,params float[] xy){
   Swoop(g,ink,w+6,xy);Swoop(g,h,w,xy);
 }
 static void Tray(Graphics g){
   E(g,"84BDD5",4,29,92,65);
   E(g,milk,3,21,94,64);
   E(g,"B8D8D5",11,30,78,46,0);
   E(g,"FFEDD2",15,34,70,42,0);
   Swoop(g,milk,3,18,80,32,86,50,89);
 }
 static void Bowl(Graphics g,string soup,string color){
   Soft(g,color,ink,6,38,13,70,29,88,51,92,73,87,91,64,94,38);
   E(g,milk,4,8,92,57);
   E(g,soup,10,16,80,44,2);
   Swoop(g,milk,3,21,68,32,76,44,80);
 }
 static void Sprig(Graphics g,float x,float y){
   P(g,"B9D940",x,y,x-13,y-3,x-17,y-17,x-5,y-13);
   P(g,leafGreen,x,y,x+1,y-12,x+16,y-18,x+14,y-6);
 }
 static void BananaChip(Graphics g,float x,float y){
   E(g,"FFD750",x-12,y-11,24,22,2);
   E(g,"FFF4BB",x-9,y-8,18,16,0);
   E(g,"D9A243",x-4,y-4,8,8,0);
 }
 static void Berry(Graphics g,float x,float y){
   Soft(g,"FF7772","D1183D",x-11,y-6,x-6,y-12,x+8,y-11,x+12,y-5,x+9,y+4,x,y+13,x-9,y+5);
   Fill(g,leafGreen,x-11,y-13,x-3,y-13,x,y-18,x+4,y-13,x+11,y-13,x+5,y-7,x-6,y-7);
   E(g,milk,x-7,y-6,5,4,0);E(g,cream,x+3,y-4,3,4,0);E(g,cream,x-2,y+3,3,4,0);
 }
 static void Butter(Graphics g,float x,float y){
   P(g,"FCA630",x-16,y,x,y-8,x+16,y,x+16,y+6,x,y+14,x-16,y+6);
   P(g,"FFF588",x-16,y,x,y-8,x+16,y,x,y+8);
 }
 static void Cream(Graphics g,float x,float y){
   Soft(g,"FFFFFF","FFDA97",x-16,y,x-17,y-8,x-10,y-16,x-7,y-21,x-10,y-27,x+2,y-25,x+12,y-17,x+17,y-8,x+16,y,x,y+4);
   Swoop(g,"FFFFFF",4,x-11,y-4,x+3,y-8,x+7,y-14);
 }
 static void Egg(Graphics g,float x,float y){
   Soft(g,"FFFFFF","FFE6AC",x-21,y+7,x-21,y-8,x-11,y-22,x+11,y-21,x+20,y-8,x+21,y+9,x+11,y+18,x-9,y+17);
   E(g,"FFA31A",x-13,y-15,26,26,2);E(g,"FFF4A8",x-8,y-10,10,7,0);
 }
 static void Bacon(Graphics g,float x,float y){
   Stroke(g,"C34031",19,x,y,x+20,y-9,x+41,y-8,x+61,y-18);
   Swoop(g,"FFE5C0",6,x-3,y-2,x+20,y-12,x+41,y-11,x+59,y-21);
   Swoop(g,"FF9D7F",3,x+3,y+5,x+20,y-3,x+43,y-2,x+63,y-13);
 }
 static void Cabbage(Graphics g){
   Soft(g,"C7ED60","4D9F32",7,58,7,41,20,37,18,21,35,22,42,10,55,18,67,9,75,22,92,25,90,42,95,55,81,69,23,70);
   Swoop(g,"E6F58E",5,25,32,49,49,66,25);
 }
 static void Bread(Graphics g,int id){
   if(id==511){
     // Three golden lobes with a soft white cut end and a glazed crust.
     Soft(g,"FFD66A","B6501B",10,36,15,21,31,13,44,17,58,11,74,16,86,20,95,36,91,51,88,75,43,92,9,71);
     Fill(g,"C7591D",44,56,91,42,86,72,43,88);
     Swoop(g,"EB983E",6,51,69,66,64,83,58);
     Swoop(g,"AC4919",4,44,18,56,29,59,44);
     Swoop(g,"B9531B",4,67,16,76,25,79,39);
     Soft(g,"F9A540","DD7025",9,70,9,48,5,38,10,28,21,24,36,28,48,40,48,52,44,60,43,90,20,82);
     Soft(g,"FFFBDE","FFD989",14,66,14,48,11,40,14,34,23,33,33,36,42,45,39,60,38,79,22,73);
     Swoop(g,"FFF3A6",5,18,20,29,17,40,21);
     L(g,cream,4,52,18,59,16); L(g,wheat,4,75,22,82,25);
     E(g,"ECB968",19,42,5,6,0);E(g,"EDB959",28,59,5,5,0); return;
   }
   if(id==932){
     Soft(g,"FED46A","C86924",35,23,12,38,5,56,7,77,17,89,29,66,45,62,77,66,86,87,94,72,93,47,70,23);
     P(g,"F9A73F",7,49,24,45,32,65,19,73);
     P(g,"F9A73F",93,49,76,45,68,65,81,73);
     Soft(g,"FFA535","DC6521",16,32,30,20,48,26,39,59,28,61);
     Soft(g,"FFA535","DC6521",84,32,70,20,52,26,61,59,72,61);
     Soft(g,cream,dough,31,16,50,10,69,16,63,43,56,68,44,68,37,43);
     Swoop(g,milk,5,39,22,50,18,61,22);L(g,wheat,4,24,34,29,47);L(g,wheat,4,76,34,71,47);return;
   }
   bool jam=id==934;
   Soft(g,"FFD369","B75118",6,50,16,30,37,16,62,15,84,25,95,52,88,73,63,86,32,85,12,74);
   E(g,"FFBA4E",14,21,70,45,0);
   Swoop(g,cream,5,18,42,26,32,36,28);
   if(id==933){
     for(int j=0;j<3;j++)for(int i=0;i<4;i++)
       E(g,(i+j)%2==0?"FFDF28":"FFF38D",30+12*i-j*3,24+12*j,12,12,2);
     Swoop(g,toasted,3,71,25,80,42,72,58);return;
   }
   if(jam){
     E(g,caramel,26,24,47,37,2);E(g,berry,29,30,41,29,0);E(g,"FFF8C9",37,34,12,6,0);
     Berry(g,67,64);return;
   }
   for(int j=0;j<6;j++)E(g,"522833",38+j*5,32+(j%3)*6,3,6,0);
   Soft(g,wheat,milk,58,64,74,55,92,62,86,76,67,83,54,76);
   E(g,"7B2542",61,63,24,13,2);E(g,"C95A69",70,65,7,4,0);
 }
 static void Pancakes(Graphics g,int id){
   for(int i=0;i<3;i++){
     int x=6+(i==1?3:0), y=57-i*16;
     E(g,"B75925",x,y,85,37);E(g,"FFD87B",x,y-6,85,36);
     E(g,"E38424",x+5,y-5,75,26,0);
   }
   string sauce=id==850?berry:id==851?cocoa:id==852?milk:"CF6A12";
   E(g,sauce,17,21,62,26,0);
   Swoop(g,sauce,9,24,35,29,44,32,66);Swoop(g,sauce,8,55,37,63,48,64,58);
   if(id==850){Berry(g,40,23);Berry(g,63,30);}
   else if(id==851){BananaChip(g,37,24);BananaChip(g,60,31);Swoop(g,cocoa,4,25,31,50,19,47,38,71,30);}
   else if(id==852){Cream(g,43,34);Cream(g,66,38);Sprig(g,57,21);}
   else if(id==853){Cream(g,39,33);Butter(g,66,33);L(g,caramel,4,26,26,46,19,38,32,59,23);}
   else{Butter(g,50,30);L(g,"FFDE60",3,23,32,28,29);}
 }
 static void Fruit(Graphics g,int id){
   switch(id){
   case 4:
     Soft(g,"FFD88E","C17B37",7,58,22,30,44,17,72,14,92,38,87,63,69,84,41,90,14,78);
     Swoop(g,"FFEEAC",6,20,52,33,34,49,27);
     E(g,"8D4E29",55,40,8,6,0);E(g,"995528",37,66,6,5,0);E(g,"995528",74,54,6,5,0);break;
   case 5:
     Soft(g,"FF6341","CE1B21",8,47,21,29,43,25,72,26,91,44,88,72,68,89,34,90,14,77);
     P(g,leafGreen,50,35,27,39,39,26,26,15,45,20,53,8,58,22,76,16,68,29,81,39,61,36,53,47);
     Swoop(g,"FFDDB1",6,19,55,22,45,28,42);break;
   case 6:
     Soft(g,"FF7961","D70E35",11,40,25,24,47,25,73,23,91,40,83,63,53,93,33,85,17,63);
     for(int j=0;j<3;j++)for(int i=0;i<4-j;i++)E(g,"FFF193",26+i*15+j*8,43+15*j,5,7,0);
     leaf(g);Swoop(g,"FFFFFF",4,19,46,22,39,28,35);break;
   case 7:
     E(g,"B8E659",10,9,81,78);
     Soft(g,"98CC36","4F9431",6,58,8,29,35,44,66,70,70,88,35,91);
     Soft(g,"C7EC69","62A72A",30,88,49,63,70,34,92,25,94,57,73,84,51,93);
     Swoop(g,"EFF6A3",5,45,84,65,69,86,40);L(g,"E0F482",4,67,65,69,50);
     Swoop(g,"B3DC4F",5,16,43,24,60,37,73);Swoop(g,cream,4,25,27,41,19,51,18);break;
   case 8:
     Stroke(g,"F8D776",5,16,94,37,50,65,24,84,20);
     for(int i=0;i<5;i++){int x=22+i*12, y=67-i*11;
       E(g,milk,x-8,y-19,13,22,2);E(g,wheat,x+4,y-5,19,13,2);}
     P(g,green,11,94,7,51,21,72,32,85,67,58,49,80,33,94);break;
   case 9:case 823:
     for(int j=0;j<4;j++){
       int x=6+(j%2)*39,y=8+(j/2)*41;
       Soft(g,id==9?"D76C65":"CFE75A",id==9?"83223E":"679F31",x,y+18,x+11,y+5,x+30,y+5,x+45,y+17,x+39,y+31,x+28,y+29,x+12,y+37,x+2,y+33);
       Swoop(g,cream,4,x+14,y+23,x+21,y+17,x+31,y+20);
     }break;
   case 500:
     for(int j=0;j<2;j++){
       int y=j*15;
       Soft(g,"FFF95F","E69411",7,34+y,29,47+y,56,42+y,75,23+y,79,6+y,88,7+y,92,32+y,83,55+y,60,71+y,32,70+y,15,57+y);
       Swoop(g,"FFF4A3",5,20,50+y,39,59+y,65,51+y,80,33+y);
       L(g,ink,5,8,36+y,10,43+y);
     }break;
   case 501:
     Soft(g,"FF7262","CE1823",10,47,20,26,39,24,50,29,68,21,87,32,91,56,78,82,64,92,47,88,31,91,16,74);
     L(g,ink,6,50,35,48,19,39,10);P(g,green,49,26,56,11,80,7,71,24,56,29);
     Swoop(g,"FFDDBB",6,23,53,25,42,32,37);break;
   case 502:
     Soft(g,"ED7730","942C22",9,81,15,51,35,22,65,15,83,31,78,55,58,77,32,85);
     Swoop(g,"FFB33E",6,15,74,35,43,65,21);Swoop(g,"8A3323",4,24,79,55,55,72,26);
     E(g,"6A3021",53,58,37,25);E(g,"9C5032",65,68,27,21);L(g,"EBA461",3,72,76,83,80);break;
   case 1127:
     E(g,"8D4B2A",4,10,69,77);Swoop(g,"D39A51",4,11,41,18,27,31,20);
     E(g,ink,27,25,7,7);E(g,ink,38,33,7,7);E(g,ink,26,41,7,7);
     E(g,"9B542B",28,40,68,52);E(g,milk,30,32,66,46);E(g,"D7BA91",38,40,50,28,0);E(g,paleBlue,41,46,45,22,0);break;
   }
 }
 static void Drink(Graphics g,int id){
   // Tall bottles and parfait cups use the original narrow texture proportions.
   if(id==504||id==542){
     bool jam=id==542;
     Soft(g,jam?"FF6968":"FFE552",jam?"B6133A":"E9861A",15,32,26,23,74,23,85,32,88,80,73,92,24,92,11,80);
     P(g,jam?red:honey,11,10,89,10,92,27,8,27);
     for(int i=0;i<4;i++)L(g,jam?milk:cream,5,16+18*i,14,16+18*i,22);
     P(g,wheat,13,45,88,45,88,77,13,77);
     if(jam)Berry(g,49,63);
     else{
       E(g,paleBlue,32,46,18,13,2);E(g,paleBlue,49,46,17,13,2);
       E(g,honey,30,54,39,20,2);L(g,ink,4,43,56,43,72);L(g,ink,4,54,56,54,72);E(g,ink,61,61,3,3,0);
     }
     L(g,milk,4,19,38,26,32);return;
   }
   if(id==822||id==541||id==505){
     bool soy=id==822, ketchup=id==541;
     Soft(g,soy?"A25A33":ketchup?"FF5842":"FFFFFF",soy?"32171A":ketchup?"B6222A":"BCDCF2",
       14,42,26,31,32,16,67,16,72,30,86,41,89,84,77,93,23,93,10,85);
     P(g,id==505?"58A9DA":red,23,7,76,7,80,21,20,21);
     P(g,id==505?blue:wheat,13,44,85,44,85,75,13,75);
     if(soy){E(g,"ABC53A",29,53,22,14,2);E(g,"7FA42B",50,57,22,14,2);}
     else if(ketchup){E(g,red,31,51,37,21,2);Sprig(g,49,55);}
     else{
       E(g,"FFFFFF",28,54,13,13,2);E(g,"FFFFFF",48,49,21,18,2);
       L(g,milk,4,34,10,49,10);
     }
     L(g,milk,5,21,37,30,30);return;
   }
   string color=id==537?red:id==538?"FFCA4D":id==540?"F78C22":id==857?wheat:id==859?"CCEB68":id==1129?"FFAAC2":"FD789A";
   Swoop(g,ink,11,54,38,69,8,88,8);L(g,id==538||id==858?red:green,6,54,38,69,8,88,8);
   P(g,paleBlue,7,21,93,21,80,92,20,92);
   P(g,color,12,32,88,32,75,86,25,86);
   E(g,color,8,19,84,21);
   L(g,milk,6,23,43,27,74);
   if(id==858||id==1129)Berry(g,29,22);
   else if(id==857)BananaChip(g,29,20);
   else if(id==540){P(g,"FF7125",16,14,36,12,40,30,10,29);Sprig(g,26,23);}
   else{E(g,id==859?green:red,28,44,47,27,2);Sprig(g,51,52);E(g,wheat,36,53,9,5,0);}
   if(id==1129){E(g,"975022",42,53,35,21,2);E(g,milk,43,50,34,14,2);}
   L(g,milk,3,32,85,65,85);
 }
 static void Frozen(Graphics g,int id){
   if(id==517||id==856){
     P(g,id==856?"73BCE5":"E97383",12,45,88,45,76,91,24,91);
     E(g,milk,9,36,82,23);
     if(id==517){
       Soft(g,milk,"F4CC8E",14,48,21,34,37,24,36,8,56,11,70,25,80,38,81,48,48,53);
       Swoop(g,"FFFFFF",6,29,43,51,34,57,24);
       Swoop(g,cream,5,29,66,48,75,70,66);
     }else{E(g,"FFFFFF",31,60,38,23,0);Sprig(g,51,78);L(g,milk,5,29,27,46,37,66,33);}
     return;
   }
   bool cone=id==547||id==849;
   if(cone){
     P(g,"E78E31",12,43,88,43,52,95,46,95);
     L(g,"FFE291",4,28,55,59,75);L(g,"FFE291",4,71,54,39,76);
     P(g,"F7BF63",10,38,91,38,86,54,15,54);
     string ice=id==547?milk:"FFC270";
     Soft(g,ice,id==547?"FFE4AE":"D77A31",7,46,10,32,25,28,20,21,42,14,47,4,68,13,71,22,82,27,81,35,92,40,88,48,48,52);
     Swoop(g,"FFFFFF",5,23,42,54,36,69,31);Swoop(g,"FFFCDE",4,31,24,46,20,56,15);
     if(id==849)Swoop(g,caramel,7,23,32,73,24,50,40,78,37);return;
   }
   if(id==1128){
     E(g,"A55021",6,26,88,66);E(g,milk,7,23,86,50);
     E(g,"FFDF69",19,19,49,46);E(g,"FFECB5",47,9,40,43);
     BananaChip(g,49,42);Sprig(g,24,31);L(g,cream,3,28,79,38,84,53,85);return;
   }
   if(id==548){
     E(g,"B4CFF3",5,55,90,38);E(g,milk,4,49,92,38);
     Soft(g,"FFC7C7","F55578",14,64,20,37,36,30,74,33,85,62,74,73,38,76);
     E(g,"DD213E",20,22,56,26);
     Berry(g,45,23);Sprig(g,60,32);L(g,"FFDFC8",5,26,47,23,58);return;
   }
   bool chocolate=id==549;
   E(g,paleBlue,25,83,50,12);L(g,ink,13,50,60,50,88);L(g,paleBlue,7,50,61,50,88);
   P(g,"95DADC",6,37,94,37,80,61,58,76,42,76,20,61);
   P(g,chocolate?cocoa:"F25064",14,43,86,43,74,56,54,67,46,67,26,56);
   if(chocolate){
     P(g,dough,68,35,74,6,90,9,79,43);
     E(g,"78402B",11,19,54,33);E(g,milk,43,23,46,29);Cream(g,48,38);
     Swoop(g,cocoa,6,19,39,64,28,33,43,77,41);E(g,berry,31,7,23,16,2);
   }else{
     Soft(g,milk,"AAE7F7",8,39,20,25,31,17,50,9,69,14,87,29,90,42,41,50);
     Swoop(g,berry,8,18,33,44,22,59,23,76,34);
     E(g,grape,25,35,14,11,2);E(g,grape,36,39,13,10,2);E(g,milk,57,32,21,14,2);
   }
 }
 static void Savory(Graphics g,int id){
   switch(id){
   case 514:
     P(g,red,3,40,13,33,88,33,97,40,91,56,9,56);
     Soft(g,"FF8C52","AF2820",10,38,22,26,75,23,91,41,86,71,70,88,25,86,11,67);
     E(g,wheat,8,10,84,55);
     E(g,"FFC341",13,15,74,45,0);
     foreach(PointF v in Arr(new float[]{21,33,34,21,60,26,46,42,68,38,26,46})){
       E(g,"CC5915",v.X,v.Y,12,9,0);E(g,"F98323",v.X+1,v.Y,9,6,0);}
     L(g,green,5,48,24,51,30);L(g,leafGreen,5,35,37,29,38);L(g,milk,6,17,63,29,74,49,77);break;
   case 515:
     E(g,"B35616",4,15,91,74);E(g,"FFA130",4,8,91,72);E(g,"DF3921",10,14,78,59,2);E(g,yellow,13,17,72,52,0);
     foreach(PointF v in Arr(new float[]{22,38,38,20,63,29,43,48}))E(g,"ED5231",v.X,v.Y,17,15,2);
     L(g,green,5,40,37,47,42);L(g,green,5,25,54,31,57);
     P(g,"FFD65D",54,44,93,74,65,92);E(g,red,64,65,14,14,2);Swoop(g,ink,9,66,91,79,88,93,75);Swoop(g,dough,5,66,91,79,88,93,75);break;
   case 522:
     P(g,"F2942E",9,11,90,11,85,89,12,89);
     P(g,wheat,9,27,90,27,85,77,12,77);
     for(int i=0;i<4;i++){L(g,caramel,3,18+i*17,18,23+i*17,18);L(g,caramel,3,18+i*17,83,23+i*17,83);}
     BananaChip(g,34,45);BananaChip(g,55,43);BananaChip(g,43,59);BananaChip(g,76,77);break;
   case 523:case 524:
     Tray(g);Cabbage(g);
     for(int i=0;i<2;i++){
       int x=10+13*i,y=23+23*i;
       Soft(g,"FFD158","BC421A",x,y+16,x+18,y,x+48,y,x+64,y+12,x+59,y+30,x+33,y+36,x+12,y+31);
       Swoop(g,wheat,4,x+10,y+12,x+19,y+6,x+33,y+5);
       if(id==524){L(g,caramel,4,x+15,y+3,x+26,y+33);L(g,caramel,4,x+38,y+2,x+50,y+31);}
       for(int z=0;z<4;z++)E(g,"CE671C",x+12+11*z,y+12+(z%2)*8,6,6,0);
     }
     if(id==523){E(g,"FFD564",7,54,35,26);E(g,wheat,11,58,28,18,0);L(g,green,4,16,65,21,70);}
     else Swoop(g,cocoa,6,20,50,46,38,38,63,74,43,68,66,82,59);break;
   case 525:case 1138:
     Stroke(g,"F8C97C",6,15,88,30,72,59,42);
     Stroke(g,id==525?dough:"C64425",30,36,62,56,45,77,23);
     Swoop(g,wheat,5,25,63,33,49,66,18);
     Swoop(g,id==525?red:yellow,6,37,64,55,66,44,46,68,53,57,32,81,34,75,19);break;
   case 526:
     for(int i=0;i<2;i++){
       int j=i*31;
       Stroke(g,"C64323",22,18,32+j,47,42+j,81,26+j);
       Swoop(g,"FF9872",4,20,26+j,46,36+j,72,26+j);
       for(int k=0;k<3;k++)L(g,"862917",3,33+11*k,34+j,38+11*k,44+j);
     }break;
   case 528:Bacon(g,16,37);Bacon(g,20,59);Bacon(g,19,82);break;
   case 530:
     Soft(g,"FDBE45","B9672E",6,63,16,33,48,15,78,20,93,38,90,63,62,81,25,86);
     P(g,"FFF2AA",12,56,26,35,54,22,80,26,88,41,68,50,40,64,23,67);
     Swoop(g,"FFA61E",7,25,55,50,43,72,34);Butter(g,54,34);
     E(g,ink,53,65,5,5,0);E(g,ink,70,57,4,4,0);Sprig(g,73,78);break;
   case 531:case 832:
     Tray(g);
     for(int k=0;k<3;k++){
       int x=k==0?32:k==1?9:54,y=k==0?14:40;
       if(id==531){
         Soft(g,"FFF6CA","E59133",x,y+25,x+4,y+12,x+16,y+3,x+31,y+10,x+36,y+24,x+34,y+39,x+8,y+41);
         for(int j=0;j<3;j++)L(g,"B9742B",3,x+9+j*7,y+11,x+12+j*7,y+22);
       }else{
         P(g,"FFDA76",x,y+8,x+36,y+8,x+32,y+37,x+19,y+42,x+3,y+36);
         E(g,wheat,x,y,36,20);E(g,leafGreen,x+12,y+3,13,12,2);
         L(g,cream,4,x+11,y+24,x+12,y+32);L(g,cream,4,x+23,y+24,x+23,y+32);
       }
     }break;
   case 532:Tray(g);Bacon(g,17,49);Bacon(g,21,74);Egg(g,36,39);Egg(g,63,55);break;
   case 533:
     Tray(g);Cabbage(g);
     Soft(g,"FFE95D","F9A213",12,54,20,34,51,28,79,35,92,62,68,79,31,82,15,74);
     Swoop(g,red,8,25,58,41,41,45,62,61,43,69,59);L(g,cream,4,25,69,49,73);break;
   case 534:case 555:case 546:
     if(id==546)Bowl(g,"BC595B",red);else {Tray(g);Cabbage(g);}
     int dy=id==546?-13:1;
     Soft(g,id==546?"FFA4A1":id==534?"FFE171":milk,id==546?"AD3950":id==534?"F29527":"EBB353",14,61+dy,24,35+dy,52,22+dy,76,30+dy,89,59+dy,63,75+dy,34,73+dy);
     for(int i=0;i<10;i++){
       int x=28+i%4*13+(i/4)*2,y=dy+34+(i/4)*11+(i%2)*5;
       E(g,id==546?grape:i%3==0?leafGreen:i%3==1?rose:id==555?honey:milk,x,y,8,8,0);
     } break;
   case 535:
     P(g,"ED9E44",7,36,92,33,54,93,43,93);
     P(g,wheat,8,37,65,46,49,91,36,79);
     E(g,milk,7,18,85,31);BananaChip(g,29,22);Cream(g,53,36);BananaChip(g,73,30);
     Swoop(g,cocoa,5,19,39,48,25,36,43,69,28);L(g,rose,8,34,60,63,66);break;
   case 536:
     P(g,"E68C32",62,42,93,15,87,50,94,81,63,63);
     E(g,dough,5,17,70,66);E(g,wheat,10,28,29,39,0);E(g,ink,22,35,8,10);
     Swoop(g,toasted,4,33,23,41,50,35,72);
     for(int i=0;i<3;i++)Swoop(g,caramel,3,44+i*8,35,51+i*8,47,44+i*8,61);
     L(g,ink,3,9,58,18,55,22,54);break;
   case 539:case 544:case 831:case 820:case 552:
     Bowl(g,id==539?"FFCA21":id==544?"FFE5AF":id==831?"FFE86D":id==552?wheat:"A85822",id==820?red:id==552?"E54536":"A8E1FA");
     if(id==539){E(g,milk,30,27,32,19,0);L(g,green,5,49,30,51,41);L(g,green,5,45,35,55,36);E(g,honey,19,30,9,11,0);}
     if(id==544){E(g,"F68F28",22,30,18,16,0);E(g,wheat,54,35,18,15,1);E(g,leafGreen,48,22,14,14,0);}
     if(id==820){P(g,milk,23,30,37,26,49,38,33,45);L(g,green,5,50,32,58,37,67,26);}
     if(id==831){E(g,"FF8136",30,25,28,22,2);Swoop(g,cream,4,34,34,39,30,50,34);Sprig(g,64,46);}
     if(id==552){for(int x=19;x<=61;x+=14){Stroke(g,"D57447",10,x,35,x+6,42,x+12,48);}E(g,red,57,17,19,14,2);}
     break;
   case 543:
     Tray(g);
     for(int i=0;i<2;i++){int x=12+i*13,y=23+i*25;
       Stroke(g,"A2C443",25,x+12,y+21,x+33,y+10,x+52,y+3);
       L(g,"D9F071",5,x+8,y+15,x+46,y-1);
       L(g,rose,10,x+28,y,x+38,y+21);
     }break;
   case 545:case 1136:
     Tray(g);
     for(int i=0;i<4;i++){
       int x=24+i*15;
       Stroke(g,id==545?"FFC746":"BD5127",5,x,32,x+6,23,x+12,42,x-5,63,x,73,x+14,64);
       Swoop(g,id==545?"FFF1A6":"E88F3D",4,x-4,43,x+4,56,x+12,62);
     }
     L(g,rose,7,28,60,36,64);L(g,rose,7,53,32,62,36);Sprig(g,64,60);break;
   case 551:case 821:
     Tray(g);
     for(int i=0;i<(id==821?1:2);i++){
       int x=id==821?50:31+i*36,y=i*18,w=id==821?38:22;
       P(g,cream,x-w,y+28,x,y+10,x+w,y+26,x+w,y+52,x,y+66,x-w,y+54);
       P(g,milk,x-w,y+28,x,y+10,x+w,y+26,x,y+43);
       L(g,"C8A776",3,x,y+45,x,y+62);
       if(id==821)Sprig(g,52,34);
     }break;
   case 553:
     Tray(g);
     E(g,milk,7,16,50,50);E(g,milk,38,23,54,56);
     E(g,"80213F",43,27,44,46,1);
     Soft(g,berry,"FF7286",50,59,56,46,65,35,78,52,75,65,60,65);
     L(g,milk,3,59,51,64,44);break;
   }
 }
 static void Cafe(Graphics g,int id){
   if(id>=837&&id<=841){
     E(g,"DA661B",7,54,86,37);E(g,"FEC355",8,48,84,34);
     Swoop(g,ink,14,9,63,19,67,37,64,51,70,64,65,75,69,90,61);
     Swoop(g,"79BB25",9,9,63,19,67,37,64,51,70,64,65,75,69,90,61);
     E(g,id==839?dough:id==841?"6B2317":"90401C",7,39,86,25);
     if(id==838)P(g,yellow,7,44,29,39,91,41,82,52,69,56,51,52,23,61);
     else if(id==840){E(g,milk,6,28,87,25);E(g,honey,34,34,32,20,2);}
     else if(id==841){Swoop(g,"F6A451",5,18,49,26,56,35,50,52,56,63,52,78,54);}
     else if(id==839){for(int i=0;i<7;i++)E(g,"FFB934",21+8*i,52+i%2*3,5,4,0);}
     else E(g,red,10,33,79,20);
     Soft(g,"FFD668","E57620",6,40,15,20,36,11,65,11,85,19,95,39,75,45,32,46);
     foreach(PointF v in Arr(new float[]{19,31,38,19,40,33,53,23,66,33,74,28}))L(g,milk,3,v.X,v.Y,v.X+3,v.Y-3);
     return;
   }
   if(id==554){
     Stroke(g,"E78D32",30,22,54,47,33,72,21);
     Stroke(g,"91C647",23,18,65,52,42,78,29);
     Stroke(g,"D44726",17,12,73,54,45,89,20);
     Swoop(g,yellow,5,23,61,43,62,37,48,58,46,54,37,77,35,73,22);
     Stroke(g,"F9AF44",24,31,79,57,59,84,41);
     Swoop(g,cream,5,26,79,39,68,63,52);return;
   }
   if(id==556||id==1193||id==1194||id==1195){
     bool sweet=id==1195,toast=id==1194, eggs=id==1193;
     P(g,dough,7,32,69,8,92,20,92,66,43,93,7,77);
     P(g,toast?honey:milk,8,63,42,77,90,48,90,64,43,92,8,76);
     P(g,sweet?milk:eggs?yellow:rose,8,50,43,69,92,39,92,55,44,81,8,64);
     if(sweet){Berry(g,60,61);Berry(g,79,49);}
     else if(eggs){E(g,milk,44,52,24,23);E(g,honey,49,58,14,11,0);}
     else Swoop(g,toast?yellow:leafGreen,8,10,53,28,57,45,66,53,56,67,55,87,42);
     P(g,"D47F35",7,34,91,20,91,38,43,66,7,53);
     P(g,toast?dough:milk,8,31,69,8,92,20,43,55,8,44);
     if(toast)for(int i=0;i<3;i++)L(g,"AD501E",4,27+i*15,29-i*4,39+i*15,42-i*6);
     else Swoop(g,wheat,5,21,33,45,37,65,21);
     return;
   }
   if(id==558){
     E(g,"C36722",5,19,90,71);E(g,dough,5,10,90,69);E(g,"BB4C17",13,18,74,52);
     L(g,wheat,6,19,35,53,66);L(g,wheat,7,32,23,71,60);L(g,wheat,6,52,20,82,46);
     L(g,"FFCE6A",7,19,50,51,20);L(g,"FFCE6A",7,30,63,73,26);L(g,"FFCE6A",6,54,66,82,40);
     Swoop(g,cream,4,13,25,22,18,36,14);return;
   }
   bool choc=id==560, coconut=id==1130,cheese=id==557;
   string icing=choc?cocoa:cheese?"FFCF55":milk;
   string sponge=choc?"A24D29":coconut?milk:"FFA73F";
   P(g,sponge,6,48,62,17,91,37,91,81,40,92,6,81);
   P(g,icing,7,58,41,69,91,51,91,66,42,80,7,69);
   if(!choc&&!cheese&&!coconut)for(int i=0;i<3;i++)E(g,id==561?honey:red,46+i*15,69-i*6,9,8,0);
   P(g,icing,5,43,64,10,91,32,94,40,91,50,42,65,5,51);
   P(g,icing,5,43,64,10,83,19,94,37,43,54);
   if(id==559){Cream(g,47,40);Berry(g,66,27);}
   if(choc){Cream(g,54,39);E(g,red,54,9,18,17);L(g,"DE9158",4,23,41,39,45,34,34,64,41);}
   if(id==561){BananaChip(g,35,39);BananaChip(g,52,29);BananaChip(g,70,24);}
   if(cheese){L(g,wheat,5,21,42,61,19,80,27);Sprig(g,63,33);}
   if(coconut){E(g,ink,42,16,36,26);E(g,milk,42,12,36,20);E(g,"9EDBDF",51,18,18,11,0);Sprig(g,36,37);}
 }
 static void Special(Graphics g,int id){
   switch(id){
   case 830:
     Tray(g);
     Soft(g,"FFF4B3","ED942C",16,66,26,22,75,22,86,63,70,75,32,75);
     E(g,"BA4514",24,9,53,26);
     Swoop(g,caramel,8,26,27,35,34,38,48);
     Swoop(g,"FCE7A0",4,33,19,45,14,58,14);L(g,milk,4,64,39,69,56);break;
   case 848:
     for(int i=0;i<3;i++){
       int x=i==0?50:i==1?26:70,y=i==0?8:42;
       P(g,caramel,x-21,y+14,x,y,x+22,y+12,x+21,y+40,x,y+51,x-21,y+40);
       P(g,"F6BC59",x-21,y+14,x,y,x+22,y+12,x,y+24);
       Fill(g,"E58837",x-19,y+17,x-2,y+26,x-2,y+48,x-19,y+38);
       L(g,wheat,3,x-10,y+12,x,y+6,x+7,y+9);
     }break;
   case 1134:
     Stroke(g,milk,9,12,88,42,62,88,12);E(g,milk,5,79,13,14);E(g,milk,14,84,12,11);
     E(g,milk,79,5,13,13);E(g,milk,84,15,11,11);
     Soft(g,"DB7432","792713",13,53,45,15,69,20,86,44,69,70,49,88,19,75);
     Swoop(g,"FFB063",5,23,52,40,31,51,27);
     L(g,cocoa,4,45,24,76,48);L(g,cocoa,4,32,39,66,64);L(g,cocoa,4,27,58,52,76);break;
   case 1135:
     Stroke(g,dough,5,26,90,52,70,54,35);
     P(g,green,14,49,32,60,45,84,20,81);
     for(int j=0;j<6;j++)for(int i=0;i<4;i++){
       int x=34-j*2+i*12,y=8+j*11;
       E(g,(i+j)%4==0?caramel:(i+j)%3==0?honey:yellow,x,y,16,15,2);
     }
     L(g,leafGreen,8,26,80,49,74,71,63);break;
   case 1137:
     Tray(g);
     for(int i=0;i<2;i++){
       int x=6+i*33,y=8+i*17;
       Soft(g,"FFE685","A84B20",x,y+49,x+24,y+5,x+36,y+7,x+55,y+51,x+47,y+64,x+8,y+62);
       P(g,"354A32",x+17,y+35,x+36,y+35,x+37,y+63,x+17,y+63);
       L(g,caramel,4,x+21,y+19,x+33,y+26);
     }break;
   case 1456:
     E(g,"BE622E",9,11,52,70);Swoop(g,"FFDD83",5,21,37,29,23,38,21);Egg(g,66,62);
     E(g,cream,25,51,43,40,2);E(g,honey,34,59,25,25,1);break;
   case 1457:
     Soft(g,"FEDD71","C55E1F",14,70,34,38,19,12,46,17,58,8,83,17,66,39,86,75,74,90,29,90);
     Stroke(g,green,5,27,35,50,38,75,34);Swoop(g,wheat,6,26,68,31,55,39,49);
     Swoop(g,toasted,4,62,47,69,62,72,78);break;
   case 1458:
     for(int i=0;i<2;i++){
       int x=18+i*29,y=51+i*21;
       Stroke(g,wheat,22,x,y,x+17,y-15,x+32,y-30);
       Stroke(g,"CC6223",23,x+7,y-7,x+16,y-16,x+24,y-23);
       E(g,milk,x-12,y-8,25,23);E(g,ink,x-4,y-1,10,9,0);
     }break;
   case 1522:case 1523:
     if(id==1522){P(g,"CE2142",5,22,77,8,93,24,95,83,25,94,6,80);P(g,"FFCF64",8,20,78,8,94,22,91,74,18,86);}
     for(int i=0;i<4;i++){
       int x=11+i%2*38,y=14+i/2*33;
       P(g,"552621",x,y+8,x+26,y,x+37,y+12,x+35,y+26,x+10,y+33,x,y+23);
       P(g,id==1522&&i==1?blush:"A95739",x,y+8,x+26,y,x+37,y+12,x+10,y+20);
       L(g,"FFC672",3,x+12,y+8,x+18,y+12,x+26,y+7);
     }break;
   case 1524:
     Fruit(g,500);
     Soft(g,cocoa,"46201B",49,58,70,40,80,19,89,19,95,49,87,72,65,85,58,74);
     L(g,blush,5,72,51,82,57);L(g,wheat,4,68,71,77,65);L(g,milk,5,85,31,87,39);break;
   case 1525:
     Fruit(g,6);
     Soft(g,"954123","57211B",14,57,31,61,46,52,64,58,85,50,82,71,54,94,30,84);
     Swoop(g,milk,4,26,70,51,62,43,78,73,63,66,73);break;
   }
 }
 static void Sushi(Graphics g,int id){
   string top=id==1140?"6199AD":id==1141?yellow:id==1142?"E0F6F6":id==1143?"F18D76":id==1991?"FF723D":"D82948";
   Soft(g,milk,"EDDDBB",11,53,24,31,70,20,91,41,84,74,41,91,18,81);
   Soft(g,top,top,5,45,18,29,68,10,89,19,96,39,73,47,27,69,8,63);
   if(id==1141)P(g,"293D31",32,24,49,18,66,46,62,82,45,89,48,58);
   else{
     for(int i=0;i<3;i++)Swoop(g,id==1142?"B7D6D8":cream,4,19+i*19,35-i*7,28+i*19,41-i*7,35+i*19,54-i*7);
     L(g,milk,3,24,30,49,20,59,19);
   }
   E(g,"DABE91",23,75,6,7,0);E(g,"DABE91",35,78,6,6,0);E(g,"DABE91",75,62,6,8,0);
 }
 static void Catch(Graphics g,int id){
   if(id==1055||id==1074){
     for(int i=0;i<4;i++){int x=20+19*i; Stroke(g,"FFE5CB",6,x,48,x-2,71,x+5,84);}
     Soft(g,"FFFDF0",id==1055?"F2A780":"EBA4CE",9,39,44,8,57,7,92,41,74,44,67,66,34,67,25,44);
     E(g,ink,34,44,9,12);E(g,ink,55,44,9,12);Swoop(g,milk,4,29,33,38,24,51,20);return;
   }
   if(id==1984){
     Swoop(g,ink,4,54,23,65,5,94,13);Swoop(g,ink,4,51,23,28,6,8,13);
     P(g,red,16,78,11,51,31,63,43,91);
     for(int i=0;i<4;i++)E(g,i%2==0?red:"FF7143",20+11*i,48-5*i,23,32);
     E(g,"F54D22",49,16,41,46);E(g,ink,76,28,8,9);L(g,milk,4,56,31,61,25);return;
   }
   string skin=id==1075?"399DAF":id==1079?"AA8E5A":id==1093?"73AE8C":id==1102?"C8793B":id==1177?"EE755C":id==1986?"EB526E":"376694";
   P(g,skin,65,49,94,21,89,50,94,78);
   P(g,id==1990?yellow:skin,23,37,39,12,56,26,68,40);
   Soft(g,skin,"D4EDBE",6,49,29,26,57,29,78,47,65,68,35,75,11,64);
   Swoop(g,id==1177?"FFB15E":id==1990?"FFDA31":milk,4,23,63,46,65,64,58);
   E(g,milk,18,37,14,15);E(g,ink,21,40,7,8,0);P(g,skin,41,50,59,43,53,55,43,60);
   if(id==1075||id==1102||id==1060)for(int i=0;i<3;i++)L(g,ink,3,39+i*9,29+i,43+i*9,36+i);
   if(id==1181||id==1990)P(g,id==1990?yellow:skin,50,67,64,87,64,62);
 }
 static bool Table(Graphics g,int id){
   switch(id){
   case 4:case 5:case 6:case 7:case 8:case 9:case 500:case 501:case 502:case 823:case 1127:
     Fruit(g,id);return true;
   case 504:case 505:case 537:case 538:case 540:case 541:case 542:case 822:case 857:case 858:case 859:case 1129:
     Drink(g,id);return true;
   case 511:case 516:case 932:case 933:case 934:
     Bread(g,id);return true;
   case 529:case 850:case 851:case 852:case 853:
     Pancakes(g,id);return true;
   case 514:case 515:case 522:case 523:case 524:case 525:case 526:case 528:
   case 530:case 531:case 532:case 533:case 534:case 535:case 536:case 539:case 543:
   case 544:case 545:case 546:case 551:case 552:case 553:case 555:case 820:case 821:
   case 831:case 832:case 1136:case 1138:
     Savory(g,id);return true;
   case 517:case 547:case 548:case 549:case 550:case 849:case 856:case 1128:
     Frozen(g,id);return true;
   case 554:case 556:case 557:case 558:case 559:case 560:case 561:case 837:case 838:case 839:
   case 840:case 841:case 1130:case 1193:case 1194:case 1195:
     Cafe(g,id);return true;
   case 830:case 848:case 1134:case 1135:case 1137:case 1456:case 1457:case 1458:
   case 1522:case 1523:case 1524:case 1525:
     Special(g,id);return true;
   case 1140:case 1141:case 1142:case 1143:case 1991:case 1992:
     Sushi(g,id);return true;
   case 1055:case 1060:case 1074:case 1075:case 1079:case 1093:case 1102:case 1177:case 1181:
   case 1984:case 1986:case 1990:
     Catch(g,id);return true;
   }
   return false;
 }
 // The packaged tutorial shows the original roll, wheat, honey and egg.
 // Project each visible silhouette into its corresponding offline atlas tile.
 static string tutorialDir;
 static void Artwork(Graphics g,string pic,Rectangle source,RectangleF target,params float[] points){
   using(var bm=new Bitmap(Path.Combine(tutorialDir,pic+".png")))
   using(var path=new GraphicsPath()){
     path.AddClosedCurve(Arr(points),.39f);
     var state=g.Save();
     g.TranslateTransform(target.X,target.Y);
     g.ScaleTransform(target.Width/source.Width,target.Height/source.Height);
     g.TranslateTransform(-source.X,-source.Y);
     using(var shadow=PenA("783A14",2f*source.Width/52))g.DrawPath(shadow,path);
     g.SetClip(path,CombineMode.Intersect);
     g.InterpolationMode=InterpolationMode.HighQualityBicubic;
     g.DrawImage(bm,0,0,bm.Width,bm.Height);
     g.Restore(state);
   }
 }
 static bool LocalArt(Graphics g,int id){
   if(id==402){
     // Full length cat to fit the 57x100 original cell.
     Swoop(g,ink,15,66,78,83,76,89,63);Swoop(g,milk,9,66,78,83,76,89,63);
     E(g,milk,22,84,23,12,4);E(g,milk,54,84,23,12,4);
     Soft(g,"FFFFFF","EBE4DB",32,48,68,48,75,64,77,81,50,89,23,81,25,63);
     P(g,milk,9,27,14,3,34,15,65,15,86,3,92,29,91,41,68,54,31,54,9,42);
     E(g,milk,7,14,87,42,2.8f);
     Fill(g,milk,10,29,16,6,35,16,63,16,85,6,90,28);
     E(g,ink,25,29,8,6,0);E(g,ink,67,29,8,6,0);
     E(g,"F8B7A1",13,36,13,4,0);E(g,"F8B7A1",74,36,13,4,0);
     Swoop(g,ink,3,39,37,44,40,50,37,56,40,61,37);
     L(g,"C4533A",5,34,56,50,58,66,56);E(g,honey,43,57,14,8,2);
     return true;
   }
   if(string.IsNullOrEmpty(tutorialDir))return false;
   if(id==511){
     Artwork(g,"Tutorial_kakou",new Rectangle(67,103,58,46),new RectangleF(4,5,92,90),
       68,139,70,131,75,122,79,118,86,110,95,107,100,107,112,104,120,106,123,112,121,120,117,125,114,131,102,141,92,145,84,146,75,147,70,145);
     return true;
   }
   if(id==0){
     Artwork(g,"Tutorial_kakou",new Rectangle(322,114,30,38),new RectangleF(8,3,84,94),
       324,127,326,118,332,119,335,114,339,116,340,121,346,117,349,121,346,127,350,127,351,132,345,137,345,142,340,145,336,147,335,151,332,150,333,146,329,146,327,151,324,150,325,144,323,139,324,136,322,131);
     return true;
   }
   if(id==504){
     Artwork(g,"Tutorial_hachimtsuKansei",new Rectangle(336,122,108,114),new RectangleF(4,4,92,92),
       349,143,352,136,364,128,387,124,412,128,430,137,436,147,443,154,441,170,436,176,436,192,426,213,407,229,384,234,359,226,344,209,338,189,341,172,345,163,343,155,348,150);
     return true;
   }
   if(id==503){
     Artwork(g,"Tutorial_tamagoKansei",new Rectangle(313,142,57,77),new RectangleF(4,4,92,92),
       337,143,348,146,359,156,366,169,363,185,362,203,353,215,338,218,325,211,316,195,314,177,319,161,327,149);
     return true;
   }
   return false;
 }
 // Decorations and supplies also use m_ObjectId. Draw reused emblems inside a
 // saved transform so a seed packet, window or workbench keeps its own scale.
 const string silver="AFCADA", sky="51A8E9", purple="AE7BD8", pink="F68EBE", wood="B56A36", rim="F6C573";
 static void Emblem(Graphics g,int id,float x,float y,float size){
   var st=g.Save(); g.TranslateTransform(x,y);g.ScaleTransform(size*.01f,size*.01f);
   Icon(g,id,"");g.Restore(st);
 }
 static void Diamond(Graphics g,float x,float y,string face){
   P(g,face,x-21,y-5,x-11,y-15,x+11,y-15,x+21,y-5,x,y+17);
   Fill(g,"FFFAE4",x-16,y-6,x-10,y-12,x,y-12,x-6,y-6);
   L(g,milk,2,x-5,y-5,x,y+11,x+6,y-5);L(g,ink,2,x-19,y-5,x+19,y-5);
 }
 static void Shovel(Graphics g,int i){
   string metal=i==1843?rim:i==1844?silver:honey;
   Stroke(g,wood,8,34,65,51,47,70,28);
   P(g,metal,9,89,9,64,28,45,54,70,36,89);
   Fill(g,i==1843?wood:i==1844?"6F92B0":"F4981C",13,85,42,63,50,71,33,85);
   L(g,cream,4,15,76,16,66,27,54);
   P(g,metal,58,11,74,8,93,27,88,42,71,34,64,26);
   P(g,milk,68,16,74,15,86,27,84,33,73,28);
   L(g,ink,14,34,65,44,56);L(g,wood,8,34,65,44,56);
 }
 static bool Supply(Graphics g,int id){
   switch(id){
   case 406:
     P(g,rim,8,58,29,36,70,36,91,59,73,87,27,87);
     P(g,wood,14,40,38,17,69,17,88,40,75,65,28,65);
     P(g,green,47,44,47,21,24,21,51,4,77,21,58,21,58,44);
     L(g,milk,4,23,73,41,73);L(g,milk,4,61,73,78,73);return true;
   case 825:case 826:
     // Bundled axes, as sold in the tools tab.
     Emblem(g,id-422,23,3,77);Emblem(g,id-422,0,16,79);
     E(g,"CA4026",45,56,52,39);E(g,"F96835",45,53,52,37);
     L(g,milk,5,51,67,59,61,59,81);
     Stroke(g,milk,4,75,62,71,65,70,75,75,81,82,79,84,70,82,63,75,62);return true;
   case 828:
     Soft(g,"FFFAE1","F59D3C",8,36,91,36,91,80,75,91,22,91,8,82);
     P(g,red,10,43,91,43,91,74,10,74);E(g,silver,7,12,86,33);E(g,paleBlue,13,17,74,22,2);
     E(g,silver,27,20,36,14,2);E(g,ink,32,23,15,8,0);
     P(g,wheat,32,57,17,50,20,59,17,68,32,62);
     E(g,milk,29,47,45,24,2);E(g,ink,60,53,6,7,0);return true;
   case 1838:
     for(int k=0;k<3;k++){
       int x=k==0?17:k==1?39:8,y=k==0?7:k==1?28:46;
       P(g,wood,x,y+15,x+39,y,x+51,y+6,x+51,y+26,x+14,y+45,x,y+35);
       Fill(g,rim,x+3,y+16,x+38,y+2,x+49,y+7,x+14,y+24);
       L(g,ink,3,x+14,y+44,x+14,y+24,x+49,y+7);
       L(g,"ECA560",3,x+20,y+29,x+42,y+19);
     }return true;
   case 1839:case 1840:case 1841:
     if(id==1841){
       var st=g.Save();g.TranslateTransform(48,46);g.ScaleTransform(1.7f,1.9f);
       Diamond(g,0,0,"74DFFF");g.Restore(st);
       Star(g,80,21,12,wheat);return true;
     }
     for(int j=0;j<3;j++){
       int x=j==0?47:j==1?24:73,y=j==0?30:j==1?62:64;
       P(g,id==1839?"6D8DB4":"D77419",x-21,y+14,x-10,y-17,x+13,y-22,x+22,y+10,x+5,y+25);
       P(g,id==1839?silver:honey,x-21,y+14,x-10,y-17,x+13,y-22,x+3,y+8);
       L(g,milk,4,x-13,y+5,x-7,y-10,x+3,y-14);
     }return true;
   case 1843:case 1844:case 1845:Shovel(g,id);return true;
   case 1847:case 1848:case 1849:case 1850:
     if(id==1847){
       E(g,honey,12,11,76,77);E(g,paleBlue,22,20,56,57);
       Star(g,50,50,24,pink);
     }else if(id==1848){
       E(g,honey,13,6,73,65);E(g,milk,21,11,57,54,2);Diamond(g,49,77,"5BD1FA");
     }else{
       E(g,id==1849?silver:honey,16,20,68,71);E(g,milk,27,33,46,46);
       Diamond(g,50,24,"75E6FF");
     }return true;
   }
   return false;
 }
 static void Flower(Graphics g,int id){
   string[] colors={sky,red,yellow,milk,pink,red,pink,yellow,"FF8A32",milk,purple,"FF8A32",red,purple,yellow,milk,purple,milk,yellow,sky,red,milk,pink,purple,milk,yellow};
   string hue=colors[id-1730];
   Stroke(g,"7CB733",6,46,49,56,69,53,91);P(g,green,51,85,30,84,13,64,39,67);
   P(g,"9BD645",56,78,67,60,89,51,80,69);L(g,"B3DF5C",3,26,72,44,79);
   if(id<=1734){
     Soft(g,hue,"BB5456",12,26,25,15,45,6,71,13,83,27,76,48,51,61,30,55);
     Swoop(g,ink,4,18,26,43,41,65,35,67,23,38,17,31,25,50,29);Swoop(g,milk,4,27,20,36,13,48,12);
   }else if(id<=1740){
     P(g,hue,13,12,34,23,47,5,60,25,81,12,75,44,60,60,38,60,20,43);
     Swoop(g,ink,3,33,23,50,40,61,47);L(g,milk,4,23,28,28,40,35,47);
   }else{
     int count=id<=1745?5:id<=1749?4:id<=1753?3:6;
     for(int i=0;i<count;i++){
       double t=i*2*Math.PI/count-Math.PI/2;
       E(g,hue,28+18*(float)Math.Cos(t),20+16*(float)Math.Sin(t),34,32);
     }
     E(g,hue,25,21,36,26,0);E(g,id<1754?yellow:"FF9523",33,26,24,21,2);
     if(id>=1754)E(g,honey,25,21,22,18,2);
     E(g,milk,36,30,8,6,0);
   }
 }
 static void FloralShop(Graphics g,int id){
   if(id>=1762){
     string band=id==1762?"C68145":id==1763?silver:honey;
     P(g,wheat,13,9,87,9,90,87,68,94,13,88);
     P(g,band,13,8,87,8,86,26,14,26);L(g,cream,3,18,14,80,14);
     P(g,band,14,75,89,75,89,87,68,94,14,88);
     Emblem(g,id==1762?1735:id==1763?1746:1755,17,23,62);
     for(int i=0;i<id-1761;i++)Star(g,50-11*(id-1762)+i*22,81,10,id==1764?milk:yellow);
   }else if(id==1757){
     E(g,green,6,12,88,76);E(g,milk,19,24,62,52);
     for(int j=0;j<9;j++){
       double t=j*2*Math.PI/9;
       int x=50+(int)(34*Math.Cos(t)),y=49+(int)(32*Math.Sin(t));
       E(g,j%3==0?pink:j%3==1?wheat:milk,x-12,y-13,24,24,2);E(g,honey,x-4,y-5,8,8,0);
     }
   }else{
     bool basket=id==1759;
     if(basket){E(g,wood,22,8,57,61);E(g,milk,29,15,43,43);}
     else P(g,id==1760?pink:wheat,7,36,87,42,60,92,42,92);
     Emblem(g,id==1760?1731:1755,1,20,51);Emblem(g,id==1760?1731:1749,50,19,50);
     Emblem(g,id==1760?1734:1736,24,5,55);
     if(basket){P(g,"D78B41",8,52,92,52,82,87,21,87);L(g,wheat,5,16,60,86,60);L(g,rim,4,22,70,81,70);}
     else{P(g,red,27,58,51,68,75,58,76,80,51,73,28,80);E(g,red,44,63,16,14);}
   }
 }
 static bool Workshop(Graphics g,int id){
   int badge; string roof;
   switch(id){
   // Differentiate the similar-looking production buildings by their actual products.
   case 205:badge=507;roof=green;break;
   case 207:badge=505;roof=sky;break;
   case 208:badge=520;roof=red;break;
   case 209:badge=528;roof=wood;break;
   case 210:badge=529;roof="F17D33";break;
   case 211:badge=537;roof=green;break;
   case 212:badge=539;roof="E39946";break;
   case 213:badge=547;roof=pink;break;
   case 214:badge=556;roof=blue;break;
   case 215:badge=559;roof=purple;break;
   case 824:badge=821;roof=green;break;
   case 829:badge=832;roof=blue;break;
   case 836:badge=838;roof=red;break;
   case 847:badge=850;roof=pink;break;
   case 855:badge=857;roof=green;break;
   case 930:badge=898;roof=sky;break;
   case 931:badge=932;roof=toasted;break;
   case 1133:badge=1135;roof=ink;break;
   case 1139:badge=1991;roof="C43D43";break;
   case 1192:badge=1193;roof=yellow;break;
   case 1455:badge=1458;roof="CC7357";break;
   case 1521:badge=1522;roof=cocoa;break;
   case 1756:badge=1758;roof=pink;break;
   case 1842:badge=1843;roof=green;break;
   case 1846:badge=1849;roof=purple;break;
   default:return false;
   }
   E(g,"99BE4F",7,77,88,17,2);P(g,rim,11,31,85,31,85,79,11,81);
   P(g,wood,63,27,63,7,78,7,78,32);
   P(g,roof,3,41,24,12,71,12,93,42,88,49,8,49);
   Fill(g,milk,23,41,35,15,45,15,39,41);
   L(g,"FFDA91",3,23,24,29,16,67,16);
   P(g,"8DC3C1",18,56,38,56,38,80,18,80);L(g,milk,3,24,66,31,60);
   E(g,cream,39,40,58,55,2);
   Emblem(g,badge,36,33,63);return true;
 }
 static void Bait(Graphics g,int id){
   // Silhouettes follow the in-game lure names (fish, octopus, frog, shell, etc.).
   Stroke(g,silver,4,51,50,53,77,42,91,24,86,23,72);
   L(g,ink,3,18,78,23,69,30,75);
   E(g,silver,41,4,16,16,3);
   switch(id){
   case 895:case 898:case 923:
     string body=id==895?"8ADAC6":id==898?sky:"EE6174";
     P(g,body,63,44,93,20,89,45,96,67);
     Soft(g,body,milk,5,44,29,20,56,19,79,41,60,61,28,66);
     if(id==923){L(g,honey,8,33,32,41,48);L(g,green,7,45,29,53,46);L(g,sky,7,56,31,64,42);}
     if(id==898){P(g,yellow,38,51,59,38,54,55);P(g,sky,29,20,44,9,63,20);}
     E(g,milk,13,29,18,20,2);E(g,ink,15,34,10,10,0);break;
   case 896:case 924:
     bool squid=id==924;
     string skin=squid?"6EE4EC":"FC7359";
     for(int j=0;j<5;j++){int x=20+j*15; Stroke(g,skin,7,50,46,x,61,x+6,72);}
     if(squid)P(g,sky,9,39,48,9,90,39,62,52,35,52);
     E(g,skin,21,14,58,46);
     E(g,ink,33,32,8,9); E(g,ink,58,32,8,9); E(g,milk,34,18,13,7,0);
     if(!squid)E(g,red,41,39,17,13,3);else{L(g,milk,4,20,37,33,31);L(g,milk,4,62,22,72,32);}break;
   case 897:
     Stroke(g,leafGreen,9,40,53,13,42,14,61,30,62);
     Stroke(g,leafGreen,9,61,53,88,42,87,61,72,62);
     E(g,"92D935",18,18,64,48);E(g,wheat,29,38,43,24,0);
     E(g,milk,20,11,23,24);E(g,milk,57,11,23,24);
     E(g,ink,27,16,10,13,0);E(g,ink,64,16,10,13,0);
     Swoop(g,ink,3,33,42,49,48,66,42);break;
   case 899:
     P(g,red,76,44,94,54,91,72,76,61,60,69,59,55);
     Stroke(g,rose,19,33,48,42,24,72,26,78,45);
     L(g,milk,5,51,18,55,30);L(g,milk,5,65,20,68,31);L(g,wheat,5,73,38,83,37);
     E(g,red,12,24,36,35);E(g,milk,12,29,15,17,2);E(g,ink,16,32,8,9,0);
     Swoop(g,ink,3,19,30,6,14,34,14);break;
   case 922:
     for(int j=0;j<2;j++)for(int k=0;k<3;k++){
       int x=j==0?27:73,y=35+k*10;L(g,ink,6,50,y,x,y,j==0?11:89,y+7);
     }
     P(g,red,23,39,6,28,4,11,17,21,27,9,35,23);
     P(g,red,77,39,94,28,96,11,83,21,73,9,65,23);
     E(g,red,21,26,58,41);E(g,milk,27,20,18,17);E(g,milk,55,20,18,17);
     E(g,ink,32,25,7,8,0);E(g,ink,60,25,7,8,0);Swoop(g,ink,3,41,50,50,55,60,50);break;
   case 1999:
     for(int k=-2;k<=2;k++)Stroke(g,k%2==0?pink:wheat,12,49,62,49+12*k,43,49+16*k,18+4*k*k);
     P(g,rose,27,67,49,56,72,67,55,72,39,72);break;
   case 2000:
     for(int i=0;i<15;i++){
       double a=i*Math.PI*2/15;
       L(g,ink,5,49,42,49+41*(float)Math.Cos(a),42+33*(float)Math.Sin(a));
     }
     E(g,"7544A1",20,20,58,42);E(g,"B288DC",27,25,24,17,0);Star(g,59,44,14,honey);break;
   }
 }
 static void Rod(Graphics g,int id){
   int i=id<910?id-900:id<930?id-920:id-1991;
   string rod=new string[]{wood,rim,green,sky,pink,red,"344356",yellow,purple,silver,silver,honey}[i];
   Stroke(g,rod,7,9,88,40,40,63,16,89,13);
   L(g,ink,12,11,87,30,59);L(g,rim,6,12,85,29,60);
   Swoop(g,ink,2,87,14,92,42,80,62,85,81);
   E(g,rod,26,55,25,25);E(g,cream,32,61,13,13,2);
   if(i==0||i==1||i==2)for(int j=0;j<=i;j++)L(g,milk,3,34+j*11,42-j*11,42+j*11,49-j*11);
   if(i==7){E(g,cream,69,35,23,30);L(g,ink,6,75,64,86,64);L(g,red,3,58,33,65,38);}
   else if(i==8){E(g,purple,64,36,31,26);E(g,cream,67,38,10,12);P(g,wheat,92,50,77,48,88,59);}
   else if(i>=9)Star(g,80,51,18,rod);
   else {E(g,i==4?pink:red,73,40,19,i==3?15:26);L(g,milk,5,76,49,89,49);}
 }
 static bool Dock(Graphics g,int id){
   if((id>=895&&id<=899)||(id>=922&&id<=924)||id==1999||id==2000){Bait(g,id);return true;}
   if((id>=900&&id<=904)||(id>=925&&id<=928)||id==2001||id==2002){Rod(g,id);return true;}
   if(id>=1975&&id<=1977){
     string hull=id==1975?wood:id==1976?sky:red;
     P(g,wheat,36,61,36,24,78,24,78,58);
     L(g,ink,6,55,25,55,7);P(g,hull,55,7,81,12,55,18);
     P(g,blue,45,32,69,32,69,44,45,44);
     P(g,hull,5,45,40,53,95,48,79,77,28,83);
     for(int i=0;i<id-1974;i++)E(g,milk,29+16*i,59,11,11,2);
     Swoop(g,sky,7,7,84,26,89,44,84,66,87,91,81);return true;
   }
   if(id>=1978&&id<=1981){
     P(g,wheat,5,20,34,10,66,20,92,12,92,76,66,89,34,78,5,88);
     L(g,"CF9B59",3,34,12,34,77);L(g,"CF9B59",3,66,21,66,87);
     Swoop(g,blue,10,15,64,39,34,60,68,86,37);
     Star(g,52,47,18,new string[]{red,green,sky,purple}[id-1978]);return true;
   }
   return false;
 }
 static void Fence(Graphics g,int id){
   string[] hues={"4D4150",wood,red,honey,sky,pink,purple,"334D94",green,"F58837"};
   string color=id==712?rim:id==807?"ADD455":id==808?wood:id==809?milk:id==810?pink:id==811?"535065":hues[id<800?id-759:id-807];
   bool iron=id>=809&&id<=811;
   Stroke(g,color,iron?5:9,10,32,49,41,93,33);Stroke(g,color,iron?5:9,10,63,49,71,93,63);
   int count=iron?5:3;
   for(int j=0;j<count;j++){
     int x=13+j*74/(count-1),y=(j==0||j==count-1)?0:7;
     if(iron){Stroke(g,color,4,x,18+y,x,47+y,x,80+y);P(g,color,x,7+y,x+6,18+y,x,27+y,x-6,18+y);}
     else{P(g,color,x-8,20+y,x,10+y,x+8,20+y,x+8,79+y,x-8,81+y);L(g,cream,3,x-3,23+y,x-3,62+y);E(g,ink,x-2,32+y,5,5,0);}
     if(id==807||id==808)E(g,rim,x-8,11+y,16,10,2);
   }
 }
 static void Seats(Graphics g,int id){
   string[] hues={milk,"504454",wood,red,yellow,sky};
   int n=id==717?2:id==719?0:id>=764&&id<=768?id-763:id>=777&&id<=782?id-777:
     id>=867&&id<=872?id-867:id==976||id==1001?2:id==1000?0:id>=1002&&id<=1004?id-999:0;
   bool table=id==976||id>=1000;
   bool chair=table||(id>=777&&id<=782)||(id>=867&&id<=872);
   string color=id==833?pink:id==834?blue:id==835?purple:hues[n];
   int x=chair&&!table?27:15,y=chair?44:49;
   L(g,ink,13,x,y+9,x,81);L(g,color,7,x,y+9,x,81);
   L(g,ink,13,98-x,y+9,98-x,80);L(g,color,7,98-x,y+9,98-x,80);
   L(g,ink,12,47,y+13,47,92);L(g,color,6,47,y+13,47,92);
   if(id<867){
     P(g,color,x-6,19,90-x,9,90-x,49,x-6,62);
     L(g,rim,4,x,25,85-x,16);L(g,ink,3,x-6,37,90-x,25);
   }
   if(id>=867){
     E(g,color,x-9,31,118-2*x,34);E(g,color,x-9,22,118-2*x,34);
     Swoop(g,wheat,4,x+2,37,43,29,63,31);
   }else{
     P(g,color,x-10,54,86-x,42,107-x,52,107-x,64,47,76,x-10,65);
     L(g,ink,3,x-8,55,47,65,103-x,53);
     L(g,wheat,3,x,54,79-x,47);
   }
   if(id==757||id==833||id==834||id==835){Emblem(g,1755,56,6,40);Emblem(g,1734,3,24,34);}
 }
 static bool Decor(Graphics g,int id){
   if(id==712||(id>=759&&id<=763)||(id>=807&&id<=816)){Fence(g,id);return true;}
   if(id==717||id==719||id==757||(id>=764&&id<=768)||(id>=777&&id<=782)||(id>=833&&id<=835)||(id>=867&&id<=872)||id==976||(id>=1000&&id<=1004)){Seats(g,id);return true;}
   if(id>=1730&&id<=1755){Flower(g,id);return true;}
   if((id>=1757&&id<=1760)||(id>=1762&&id<=1764)){FloralShop(g,id);return true;}
   if(id==1729){Emblem(g,200,0,0,99);Emblem(g,1735,31,12,44);Emblem(g,1754,49,33,44);return true;}
   if(id==704||id==705||id==706||id==707||id==708||id==709||id==710||(id>=751&&id<=753)||id==755||(id>=771&&id<=775)||(id>=817&&id<=819)||(id>=919&&id<=921)){
     int kind=id==704?1755:id==705?1735:id==706?1749:id==707?1734:id==708?1746:id==709?1752:id==710?1742:
       id==751?1742:id==752?1749:id==753?1745:id==755?1754:id==771?1739:id==772?1737:id==773?1731:id==774?1730:id==775?1750:
       id==817?1752:id==818?1744:id==819?1743:id==919?1734:id==920?1740:1732;
     E(g,leafGreen,5,65,90,23);Emblem(g,kind,0,22,61);Emblem(g,kind,40,24,59);
     Emblem(g,id==755?1735:kind,17,1,68);
     if(id==704)E(g,cocoa,40,18,19,18,2);
     if(id==708||id==709)for(int x=0;x<3;x++)Stroke(g,id==708?purple:rim,7,18+x*27,42,21+x*27,26,27+x*27,11);
     return true;
   }
   switch(id){
   case 700:case 846:
     Soft(g,"FFDE64","D18325",6,39,26,14,68,15,93,35,94,72,81,85,24,87,7,74);
     for(int j=0;j<5;j++)L(g,wheat,4,10+j*3,45+j*8,86,39+j*8);
     L(g,wood,8,23,25,36,37,36,84);L(g,wood,8,56,17,71,34,71,84);
     if(id==846){E(g,wheat,28,24,52,35);E(g,dough,35,29,39,21,0);}return true;
   case 701:case 1052:
     Stroke(g,wood,7,50,89,50,66,50,31);L(g,ink,7,10,51,89,51);
     P(g,id==701?sky:pink,10,41,40,38,62,38,89,42,83,60,66,58,74,79,25,79,31,58,15,60);
     E(g,wheat,27,15,46,35);E(g,ink,35,29,5,7,0);E(g,ink,59,29,5,7,0);
     P(g,rim,12,26,28,21,39,6,61,6,73,20,89,26);
     L(g,red,6,32,19,69,19);L(g,red,7,38,47,66,47,68,60);return true;
   case 702:case 703:
     Stroke(g,wood,9,51,90,51,72,51,52);
     if(id==702)Soft(g,"B6D93A","459E2E",6,33,18,13,37,9,51,23,66,9,85,13,94,32,78,55,50,76,22,56);
     else Star(g,50,44,40,green);
     L(g,wheat,4,24,24,34,20);return true;
   case 711:case 749:
     P(g,wood,16,20,82,20,86,66,94,76,66,87,25,88,5,75,15,61);
     for(int x=20;x<81;x+=14)L(g,"D99048",4,x,43,x-3,71);
     if(id==749){Swoop(g,ink,8,17,44,50,51,83,44);Swoop(g,ink,8,15,70,50,76,84,70);}
     E(g,rim,11,9,77,30);E(g,id==711?"DF984E":ink,22,14,54,18,2);if(id==711)E(g,wheat,36,18,26,9,2);return true;
   case 713:case 1032:
     P(g,wood,8,18,64,27,83,16,75,57,23,64);P(g,rim,8,18,64,28,83,16,36,8);
     L(g,rim,4,18,38,44,44,75,35);Stroke(g,wood,6,54,58,80,63,94,57);
     for(int j=0;j<2;j++){E(g,ink,10+j*44,50,33,38);E(g,cream,18+j*44,58,17,22);}return true;
   case 714:case 750:
     Soft(g,"AEDE46","32822F",6,34,33,16,86,18,94,31,94,69,69,86,7,77);
     Fill(g,"A1D74A",8,34,35,18,86,20,63,38);L(g,leafGreen,4,66,44,66,79);
     E(g,"DCFF7A",19,27,22,7,0);
     if(id==750){Emblem(g,1733,18,33,29);Emblem(g,1734,60,37,28);}return true;
   case 715:
     Fence(g,712);Stroke(g,wood,8,12,74,12,15,88,15,88,75);L(g,ink,4,12,75,45,37,88,75);return true;
   case 716:
     Stroke(g,wood,9,42,91,55,71,57,40);
     for(int i=0;i<5;i++){var st=g.Save();g.TranslateTransform(53,38);g.RotateTransform(-147+76*i);
       P(g,green,0,0,21,-12,41,-7,35,1,27,-2,19,4);g.Restore(st);}
     E(g,wood,35,38,17,14);E(g,rim,50,36,15,14);return true;
   case 718:case 720:case 725:case 754:case 939:case 1795:case 1906:
     Emblem(g,id==720||id==939||id==1795?408:409,2,0,96);
     if(id==754||id==725||id==718||id==1906){for(int i=0;i<5;i++)E(g,id==754?pink:id==725?red:id==1906?yellow:cream,14+i*15,i%2==0?35:23,12,12,1);}
     if(id==939)Star(g,51,19,14,yellow);return true;
   case 721:case 983:
     Stroke(g,"436782",6,50,91,50,61,50,38);E(g,ink,26,83,49,12);
     P(g,yellow,26,23,72,23,65,56,34,56);P(g,id==721?"3B7D82":red,17,23,50,4,83,23);
     L(g,ink,3,50,25,50,53);L(g,milk,4,37,31,38,42);return true;
   case 722:case 806:case 845:
     E(g,"8DCC57",5,10,91,79);E(g,"4DB2DA",10,15,80,67);Swoop(g,paleBlue,5,21,52,45,65,77,47);
     E(g,"93D436",15,25,39,23);E(g,"8FB533",59,42,26,20);if(id==845)Emblem(g,1734,21,16,45);return true;
   case 723:
     Stroke(g,leafGreen,17,49,77,50,42,52,14);Stroke(g,green,12,49,54,22,54,17,36);Stroke(g,green,11,58,42,77,41,84,21);
     P(g,toasted,28,66,72,66,63,91,35,91);Emblem(g,1742,30,1,38);return true;
   case 726:case 769:case 770:case 799:case 800:
     Soft(g,id==726?pink:id==769?sky:id==770?yellow:id==799?purple:green,wood,7,28,50,14,91,28,88,64,58,83,21,80);
     P(g,milk,19,44,24,26,39,36,60,36,76,26,80,47,70,66,33,66);
     E(g,ink,33,45,6,8,0);E(g,ink,59,45,6,8,0);L(g,ink,3,42,56,50,58,56,56);return true;
   case 727:
     P(g,wood,8,22,65,11,92,32,91,78,33,89,8,71);
     P(g,toasted,8,22,66,11,94,28,91,46,31,53,8,43);
     L(g,honey,5,8,44,33,56,91,45);L(g,yellow,5,42,52,42,82);L(g,yellow,5,82,48,82,76);E(g,honey,50,40,26,26);E(g,ink,59,49,8,10,0);return true;
   case 729:case 788:case 986:case 987:case 988:
     for(int j=0;j<3;j++)L(g,ink,7,15+34*j,51,13+37*j,84-j%2*9);
     E(g,id==729?red:id==788?wood:id==986?pink:id==987?honey:sky,4,21,92,48);
     E(g,id==729?"468CBD":cream,15,28,70,32);
     Swoop(g,milk,3,19,37,34,29,53,29);if(id==788)E(g,red,24,36,16,13);return true;
   case 732:case 905:
     Stroke(g,wood,13,16,60,51,72,82,87);Stroke(g,rim,13,16,87,51,72,82,60);
     Soft(g,red,dough,20,58,39,26,37,7,57,22,62,38,72,26,81,54,57,72,35,70);
     P(g,yellow,34,55,51,30,64,59,51,69);return true;
   case 733:case 881:case 882:case 883:case 884:case 885:case 886:case 887:case 888:case 889:case 890:case 891:
     string tile=id==733?red:new string[]{milk,pink,"FFD6DE",red,wood,honey,"FF8C31",sky,purple,blue,"84DCA3"}[id-881];
     P(g,wood,5,46,50,13,95,46,95,56,50,88,5,56);P(g,tile,5,46,50,13,95,46,50,78);
     L(g,wheat,3,17,46,50,21,83,46);if(id==733){L(g,milk,6,25,32,70,63);L(g,milk,6,25,63,70,32);}return true;
   case 1907:
     Soft(g,"E1F364","EDBA3E",13,64,31,43,41,22,59,23,70,43,87,70,75,87,28,88);
     Sprig(g,50,24);L(g,milk,5,27,59,34,50);return true;
   }
   return false;
 }
 static void Icon(Graphics g,int id,string label){
 if(LocalArt(g,id)||Table(g,id)||Produce(g,id)||Kitchen(g,id))return;
 if(Supply(g,id)||Workshop(g,id)||Dock(g,id)||Decor(g,id))return;
 if(Barn(g,id))return;
 if(id==200){
 P(g,"8E4822",1,47,50,1,99,47,99,55,50,99,1,55);
 P(g,"CB8045",1,47,50,1,99,47,50,93);
 for(int i=0;i<5;i++){L(g,"9F572B",6,11+i*9,49+i*8,51+i*9,12+i*8);L(g,"F2AB5B",3,13+i*9,48+i*8,51+i*9,13+i*8);}
 return;}
 if(id==0){P(g,green,20,92,8,44,31,57,42,86,52,64,90,49,67,82); L(g,ink,6,26,92,75,14);
 for(int i=0;i<4;i++){E(g,honey,24+10*i,39-10*i,18,27,2);E(g,"FFAE18",42+10*i,57-10*i,25,16,2);} E(g,cream,70,4,17,21,2); return;}
 if(id==3){leaf(g);P(g,"FF8C21",20,94,33,39,51,25,76,34,78,54);L(g,cream,5,43,41,55,48);return;}
 if(id==2){for(int i=0;i<6;i++)E(g,"F488AD",(float)(30+Math.Cos(i*1.05)*22),(float)(30+Math.Sin(i*1.05)*22),40,40);E(g,honey,32,32,38,38);return;}
 if(id==401){E(g,"DB8218",6,8,88,85);E(g,"FFDA42",7,6,84,79);E(g,honey,16,14,66,62,2);L(g,cream,10,24,51,68,37);return;}
 if(id==400){P(g,"E63857",5,38,26,14,74,14,95,38,50,89);L(g,"FF96A0",6,14,37,82,37);return;}
 if(id==503){E(g,"F2BE80",6,4,88,92);E(g,milk,10,6,79,82,0);E(g,"FFFFFF",21,22,13,25,0);return;}
 if(id==-2){P(g,"CF9050",7,16,93,16,93,85,7,85);L(g,"875731",6,13,23,88,78);L(g,"875731",6,13,78,88,23);return;}
 string[] colors={ "FFBA48","71BF93","F08975","8FCADF","F0A5B8","DFAD66" };
 E(g,colors[Math.Abs(id)%6],5,6,90,88,4);E(g,cream,11,10,77,75,0);
 var f=new Font(FontFamily.GenericSansSerif, label.Length>3?24:31,FontStyle.Bold,GraphicsUnit.Pixel);
 using(f)using(var br=new SolidBrush(C(ink)))using(var sf=new StringFormat()){sf.Alignment=StringAlignment.Center;sf.LineAlignment=StringAlignment.Center;g.DrawString(label,f,br,new RectangleF(0,0,100,96),sf);}
 }
 public static void Main(string[] args){
 tutorialDir=args.Length>2?args[2]:null;
 using(var bmp=new Bitmap(2048,2048,PixelFormat.Format32bppArgb))
 using(var g=Graphics.FromImage(bmp)){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 foreach(string line in File.ReadAllLines(args[0])){
 var v=line.Split(' ');int id=int.Parse(v[0]);var st=g.Save();
 g.TranslateTransform(int.Parse(v[1]),int.Parse(v[2]));g.ScaleTransform(int.Parse(v[3])/100f,int.Parse(v[4])/100f);
 g.SetClip(new RectangleF(0,0,100,100),CombineMode.Intersect);
 Icon(g,id,v[5]);g.Restore(st);}
 bmp.Save(args[1],ImageFormat.Png);
 }}}

