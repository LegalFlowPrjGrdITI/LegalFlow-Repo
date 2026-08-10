import { AdminActivity } from './../../models/admin-activity.model';
import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../services/admin.service';
import { RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';


import {
  lucideUsers,
  lucideUserRound,
  lucideBriefcaseBusiness,
  lucideUserPlus,
  lucideUpload,
  lucideFileText,
  lucidePlus,
  lucideActivity
} from '@ng-icons/lucide';


@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    NgIcon
  ],
  providers:[
    provideIcons({
      lucideUsers,
      lucideUserRound,
      lucideBriefcaseBusiness,
      lucideUserPlus,
      lucideUpload,
      lucideFileText,
      lucidePlus,
      lucideActivity
    })
  ],
  templateUrl:'./admin-dashboard.html',
  styleUrl:'./admin-dashboard.css'
})
export class AdminDashboard {


private adminService = inject(AdminService);



statistics = signal({
  totalUsers:0,
  lawyersCount:0,
  clientsCount:0,
  newUsersCount:0
});



cards = computed(()=>{

const data = this.statistics();

return [

{
 title:'إجمالي المستخدمين',
 value:data.totalUsers,
 icon:'lucideUsers'
},

{
 title:'عدد المحامين',
 value:data.lawyersCount,
 icon:'lucideBriefcaseBusiness'
},

{
 title:'عدد العملاء',
 value:data.clientsCount,
 icon:'lucideUserRound'
},

{
 title:'مستخدمين جدد هذا الشهر',
 value:data.newUsersCount,
 icon:'lucideUserPlus'
}

]

});



quickActions = [

{
 title:'إدارة المستخدمين',
 icon:'lucideUsers',
 link:'/admin/users'
},

{
 title:'رفع ملف قانوني',
 icon:'lucideUpload',
 link:'/admin/upload-law-file'
},

{
 title:'ملفات القوانين',
 icon:'lucideFileText',
 link:'/admin/law-files'
},

{
 title:'إضافة مستخدم جديد',
 icon:'lucidePlus',
 link:'/admin/users'
}

];



activities = signal<AdminActivity[]>([]);



ngOnInit(){

 this.loadStatistics();
 this.loadActivities();

}



loadStatistics(){

this.adminService.getStatistics()
.subscribe({

next:(res)=>{

this.statistics.set({

 totalUsers:res.totalUsers,
 lawyersCount:res.lawyersCount,
 clientsCount:res.clientsCount,
 newUsersCount:res.newUsersCount

});

}


});


}

loadActivities(){

  this.adminService.getRecentActivities()
  .subscribe({

    next:(res)=>{

      this.activities.set(res);

    },

    error:(err)=>{

      console.error('Activities Error:', err);

    }

  });

}



}