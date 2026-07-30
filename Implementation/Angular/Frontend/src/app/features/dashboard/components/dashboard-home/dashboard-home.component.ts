import { Component, inject } from '@angular/core';
import { ChatHubService } from '../../../client/services/chat-hub';

@Component({
  selector: 'app-dashboard-home',
  standalone: true,
  imports: [],
  templateUrl: './dashboard-home.component.html',
  styleUrl: './dashboard-home.component.css'
})
export class DashboardHomeComponent {
private readonly chatHub=inject(ChatHubService);
  ngOnInit() {
    this.chatHub.startConnection();
  }
}