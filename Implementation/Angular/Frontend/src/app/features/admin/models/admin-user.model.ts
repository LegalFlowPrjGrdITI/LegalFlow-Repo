export interface AdminUser {

  id:string;

  name:string;

  email:string;

  phoneNumber:string | null;

  status:string;

  createdAt:string;

  lastLogin:string | null;

  role:string;

}



export interface AdminUsersResponse {

  data:AdminUser[];

  currentPage:number;

  totalPages:number;

  totalCount:number;

  pageSize:number;

  hasPreviousPage:boolean;

  hasNextPage:boolean;

}



export interface AdminStatistics {

  totalUsers:number;

  lawyersCount:number;

  clientsCount:number;

  newUsersCount:number;

}

export interface AdminUserDetails {

id:string;

name:string;

email:string;

phoneNumber:string | null;

status:string;

role:string;

address:string | null;

country:string | null;

createdAt:string;

lastLogin:string | null;

}

export interface AdminLawFile {

 id:string;

 fileName:string;

 categoryName:string;

 status:string;

 fileSize:number;

 createdAt:string;

}