import { NotificationListComponent } from './../../components/notification-list/notification-list';
import { ChangeDetectorRef, Component, inject } from '@angular/core';import { CommonModule } from '@angular/common';
import { NotificationService } from '../../services/notification.service';
import { NotificationModel } from '../../models/notification.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-notifications-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NotificationListComponent
  ],
  templateUrl: './notifications-page.html',
  styleUrl: './notifications-page.css'
})
export class NotificationsPageComponent {


  private readonly notificationService =
    inject(NotificationService);

private readonly cdr = inject(ChangeDetectorRef);

  notifications: NotificationModel[] = [];

  loading = false;


  activeFilter: 'all' | 'read' | 'unread' = 'all';

  selectedType: number | null = null;


  constructor() {
    console.log('Notifications Page Loaded');
  }

  ngOnInit(): void {

    this.loadNotifications();

  }



  loadNotifications() {

  this.loading = true;

  this.notificationService
    .getMyNotifications()
    .subscribe({

      next: (res:any) => {

        this.notifications = res.data ?? [];

        this.loading = false;

        this.cdr.detectChanges();

      },


      error: (err) => {

        console.log(
          'Notifications loading error',
          err
        );

        this.loading = false;

        this.cdr.detectChanges();

      }

    });

}

  get filteredNotifications(): NotificationModel[] {

    let result = [...this.notifications];


    if (this.activeFilter === 'read') {
      result = result.filter(n => n.isRead);
    }


    if (this.activeFilter === 'unread') {
      result = result.filter(n => !n.isRead);
    }


    if (this.selectedType !== null) {
      result = result.filter(
        n => n.eventType === Number(this.selectedType)
      );
    }


    return result;

  }


  markAllAsRead() {

    const unreadNotifications = this.filteredNotifications.filter(
      n => !n.isRead
    );

    if (unreadNotifications.length === 0) {
      return;
    }


    unreadNotifications.forEach(notification => {

      this.notificationService
        .markAsRead(notification.id)
        .subscribe({

          next: () => {

            const item = this.notifications.find(
              n => n.id === notification.id
            );

            if (item) {
              item.isRead = true;
            }

          },

          error: (err) => {
            console.log(
              'Mark all read error',
              err
            );
          }

        });

    });

  }


  markAsRead(id: string) {


    this.notificationService
      .markAsRead(id)
      .subscribe({

        next: () => {


          const notification =
            this.notifications.find(
              n => n.id === id
            );


          if (notification) {

            notification.isRead = true;

          }


        },


        error: (err) => {

          console.log(
            'Mark read error',
            err
          );

        }

      });


  }



}