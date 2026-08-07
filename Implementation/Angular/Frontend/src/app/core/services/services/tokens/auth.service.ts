
// import { RegisterRequest, LoginRequest, LoginResponse } from './../models/auth-model';
// import { inject, Injectable } from '@angular/core';



// import { HttpClient }
// from '@angular/common/http';

// import { Router }
// from '@angular/router';

// import { Observable, tap }
// from 'rxjs';





// import { TokenService }
// from './token.service';

// import { AuthState }
// from '../state/auth.state';

// @Injectable({
//   providedIn: 'root',
// })
// export class AuthService {


//   private readonly apiUrl =environment.apiUrl;
  

//   constructor(
//   private http: HttpClient,
//   private tokenService: TokenService,
//   private authState: AuthState,
//   private router: Router
// ) {}


// private cartManager=inject(CartManagerService)

// login(
//   request: LoginRequest
// ): Observable<LoginResponse> {

//   return this.http.post<LoginResponse>(
//     `${this.apiUrl}/Auth/login`,
//     request
//   ).pipe(

//     tap(response => {

//       this.tokenService.saveToken(
//         response.token
//       );

//       const user =
//         this.tokenService.getCurrentUser();

//       if (user) {
//         this.authState.setUser(user);
         

//         if (user.role === 'Customer') {

//       this.cartManager.loadCart();

//         }

//       }

//     })

//   );
// }





// register(
//   request: RegisterRequest
// ): Observable<any> {

//   return this.http.post(
//     `${this.apiUrl}/Auth/register`,
//     request
//   );

// }


// redirectAfterLogin(): void {

//   const user =
//     this.authState.currentUser();

//   if (!user) return;

//   switch (user.role) {

//     case 'Vendor':
//       this.router.navigate(
//         ['/vendor']
//       );
//       break;

//     case 'Admin':
//       this.router.navigate(
//         ['/admin']
//       );
//       break;

//     default:
//       this.router.navigate(
//         ['/']
//       );
//       break;
//   }
// }




// cartState=inject(CartState)
// logout(): void {

//   this.tokenService.removeToken();

//   this.authState.clear();

  
//   this.cartState.clear();

//   this.router.navigate(['/']);

// }



// initializeAuth(): void {

//   this.authState.initialize();

//   const user =
//     this.authState.currentUser();

//   if (
//     user &&
//     user.role === 'Customer'
//   ) {

//     this.cartManager.loadCart();

//   }


  

// }


// }
