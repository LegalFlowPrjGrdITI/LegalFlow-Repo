import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Login } from "./features/login/component/login";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Login],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
