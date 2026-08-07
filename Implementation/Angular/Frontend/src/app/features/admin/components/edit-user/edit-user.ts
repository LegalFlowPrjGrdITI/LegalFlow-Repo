import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { AdminService } from '../../services/admin.service';


@Component({

selector:'app-edit-user',

standalone:true,

imports:[
  CommonModule,
  FormsModule
],

templateUrl:'./edit-user.html',

styleUrl:'./edit-user.css'

})


export class EditUser implements OnInit {


userId:string='';


loading=false;

saving=false;


user:any={

name:'',

phoneNumber:'',

role:'',

status:''

};



roles=[

'Admin',
'Lawyer',
'Client'

];


statuses=[

'Active',
'Pending',
'Disabled'

];



constructor(

private route:ActivatedRoute,

private router:Router,

private adminService:AdminService,

private cdr:ChangeDetectorRef

){}



ngOnInit(){


this.userId =
this.route.snapshot.paramMap.get('id')!;


this.loadUser();


}




loadUser(){


this.loading=true;


this.adminService
.getUserById(this.userId)
.subscribe({

next:(res)=>{

this.user=res.data;

this.loading=false;

this.cdr.detectChanges();

},


error:(err)=>{


console.log(err);

this.loading=false;


}

});


}





save(){


this.saving=true;


const data={

id:this.userId,

name:this.user.name,

phoneNumber:this.user.phoneNumber,

role:this.user.role,

status:this.user.status

};



this.adminService
.updateUser(this.userId,data)
.subscribe({

next:()=>{

this.saving=false;

this.cdr.detectChanges();

this.back();

},


error:(err)=>{

console.log(err);

this.saving=false;

this.cdr.detectChanges();

}

});


}





back(){


this.router.navigate([
'/admin/users'
]);


}



}