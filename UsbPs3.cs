using System;
using System.Runtime.InteropServices;
using System.IO;
using Microsoft.Win32.SafeHandles;
public static class UsbPs3 {
 [DllImport("hid.dll",SetLastError=true)]static extern bool HidD_GetFeature(SafeFileHandle h, [In,Out] byte[] data,int len);
 [DllImport("hid.dll")]static extern bool HidD_GetProductString(SafeFileHandle h,[Out] byte[] data,int len);
 public static string Product(string path){
 if(path==null||!path.Contains("vid_054c&pid_0268",StringComparison.OrdinalIgnoreCase))return "";
 try{using var h=File.OpenHandle(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
 var name=new byte[256];if(HidD_GetProductString(h,name,256))return System.Text.Encoding.Unicode.GetString(name).TrimEnd((char)0);}catch{}
 return "";}
 public static bool Activate(string path){
 if(path==null||!path.Contains("vid_054c&pid_0268",StringComparison.OrdinalIgnoreCase))return false;
 using var h=File.OpenHandle(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite);
 var buf=new byte[64];buf[0]=0xf2;return HidD_GetFeature(h,buf,buf.Length);
 }
}

