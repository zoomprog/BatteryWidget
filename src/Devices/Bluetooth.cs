using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Devices.Enumeration;
using Windows.Storage.Streams;

public partial class Peripheral {
 const string Container="System.Devices.Aep.ContainerId";
 const string Address="System.Devices.Aep.DeviceAddress";
 static string Property(DeviceInformation device,string name){
  object v;return device.Properties.TryGetValue(name,out v)?Convert.ToString(v):"";
 }
 static int BatteryByte(byte value){return value<=100?value:-1;}
 static async Task<T> WaitFor<T>(Windows.Foundation.IAsyncOperation<T> operation,CancellationToken cancel){
  var info=(Windows.Foundation.IAsyncInfo)operation;
  while(info.Status==Windows.Foundation.AsyncStatus.Started){
   if(cancel.IsCancellationRequested){info.Cancel();cancel.ThrowIfCancellationRequested();}
   await Task.Delay(30);
  }
  try{return operation.GetResults();}finally{info.Close();}
 }
 static async Task<int> ReadBle(string id,CancellationToken cancel){
  using(var device=await WaitFor(BluetoothLEDevice.FromIdAsync(id),cancel)){
   if(device==null||device.ConnectionStatus!=BluetoothConnectionStatus.Connected)return -1;
   var result=await WaitFor(device.GetGattServicesForUuidAsync(GattServiceUuids.Battery),cancel);
   if(result.Status!=GattCommunicationStatus.Success)return -1;
   try{
    foreach(var service in result.Services){
     var chars=await WaitFor(service.GetCharacteristicsForUuidAsync(GattCharacteristicUuids.BatteryLevel),cancel);
     if(chars.Status!=GattCommunicationStatus.Success)continue;
     foreach(var ch in chars.Characteristics){
      if((ch.CharacteristicProperties&GattCharacteristicProperties.Read)==0)continue;
      var read=await WaitFor(ch.ReadValueAsync(BluetoothCacheMode.Uncached),cancel);
      if(read.Status!=GattCommunicationStatus.Success||read.Value==null||read.Value.Length!=1)continue;
      using(var reader=DataReader.FromBuffer(read.Value))return BatteryByte(reader.ReadByte());
     }
    }
   }finally{foreach(var service in result.Services)service.Dispose();}
  }
  return -1;
 }
 static Peripheral MergeBluetooth(List<Peripheral> items,string key,string name,int level){
  var row=items.Find(x=>x.Id==key);
  if(row==null){
   row=new Peripheral(name,"Bluetooth",-1,false){Id=key};
   items.Add(row);
  }
  if(!string.IsNullOrWhiteSpace(name))row.Name=name;
  if(level>=0&&level<=100)row.Percent=level;
  row.Status=row.Percent>=0?"Bluetooth":"Bluetooth · нет данных";
  return row;
 }
 static async Task BluetoothDevices(List<Peripheral> items,Dictionary<string,string> addresses){
  using(var timeout=new CancellationTokenSource(6500)){
   var token=timeout.Token;
   foreach(bool le in new[]{false,true}){
    try{
     var filter=le?BluetoothLEDevice.GetDeviceSelectorFromConnectionStatus(BluetoothConnectionStatus.Connected)
                  :BluetoothDevice.GetDeviceSelectorFromConnectionStatus(BluetoothConnectionStatus.Connected);
     var devices=await WaitFor(DeviceInformation.FindAllAsync(filter,new[]{Container,Address},DeviceInformationKind.AssociationEndpoint),token);
     foreach(var d in devices){
      string address=Property(d,Address).Replace(":","").Replace("-","");
      Guid guid;string key;
      if(!addresses.TryGetValue(address,out key)){
       key=Guid.TryParse(Property(d,Container),out guid)&&guid!=Guid.Empty?
        "win:"+Convert.ToBase64String(guid.ToByteArray()):"bt:"+(address.Length>0?address:d.Id);
      }
      if(address.Length==12)addresses[address]=key;
      var row=MergeBluetooth(items,key,string.IsNullOrWhiteSpace(d.Name)?"Bluetooth":d.Name,-1);
      if(le&&row.Percent<0&&!token.IsCancellationRequested){
       try{
        int v=await ReadBle(d.Id,token);
        if(v>=0)MergeBluetooth(items,key,row.Name,v);
       }catch(Exception e){Console.WriteLine(e.Message);}
      }
     }
    }catch(Exception e){Console.WriteLine(e.Message);}
   }
  }
 }
}
