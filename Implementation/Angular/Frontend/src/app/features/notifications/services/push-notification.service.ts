import { Injectable, inject } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { TokenStorageService } from '../../auth/services/token-storage.service';


@Injectable({
  providedIn:'root'
})
export class PushNotificationService {


private hubConnection?: signalR.HubConnection;

private readonly tokenStorage = inject(TokenStorageService);



async startConnection(){

 if(
   this.hubConnection &&
   this.hubConnection.state === signalR.HubConnectionState.Connected
 ){
   return;
 }


 this.hubConnection =
 new signalR.HubConnectionBuilder()

.withUrl(
 'https://localhost:7081/notificationHub',
 {
   accessTokenFactory:()=>{
    return this.tokenStorage.get() ?? '';
   }
 })

.withAutomaticReconnect()

.build();


await this.hubConnection.start();


console.log('Notification SignalR Connected');

}




onNotificationReceived(
 callback:(notification:any)=>void
){

 this.hubConnection?.off(
  'ReceiveNotification'
 );


 this.hubConnection?.on(
  'ReceiveNotification',
  callback
 );

}



stopConnection(){

 return this.hubConnection?.stop()
 ?? Promise.resolve();

}


}