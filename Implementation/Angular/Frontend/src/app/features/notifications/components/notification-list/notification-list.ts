import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { NotificationModel } from '../../models/notification.model';


@Component({
  selector: 'app-notification-list',
  standalone: true,
  imports: [
    CommonModule,
  DatePipe
  ],
  templateUrl: './notification-list.html',
  styleUrl: './notification-list.css'
})
export class NotificationListComponent {


  @Input()
  notifications: NotificationModel[] = [];



  @Output()
  markRead = new EventEmitter<string>();



  onMarkRead(id:string){

    this.markRead.emit(id);

  }



}