import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NotFoundComponent } from '../../shared/not-found-general/not-found-general';

@Component({
  selector: 'app-not-found-page',
  imports: [NotFoundComponent],
  templateUrl: './not-found-page.html',
  styleUrl: './not-found-page.css',
})
export class NotFoundPage {

  routers=inject(Router)
  goToCasesList(){

    this.routers.navigate(['/cases']);
  }
}
