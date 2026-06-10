import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Button } from "./shared/ui/button/button";
import { Tag } from "./shared/ui/tag/tag";
import { Card } from "./shared/ui/card/card";
import { InputComponent } from "./shared/ui/input-component/input-component";
import { Checkbox } from "./shared/ui/checkbox/checkbox";
import { Radio } from "./shared/ui/radio/radio";
import { Progress } from "./shared/ui/progress/progress";
import { FileUpload } from "./shared/ui/file-upload/file-upload";
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { faSolidScaleBalanced, faSolidGavel } from '@ng-icons/font-awesome/solid'; 
import { lucideSearch,lucideActivity, lucideGavel } from '@ng-icons/lucide';
@Component({
  selector: 'app-root',
  imports: [NgIconComponent,RouterOutlet, Button, Tag, Card, InputComponent, Checkbox, Radio, Progress, FileUpload,CommonModule,FormsModule,ReactiveFormsModule],
  providers: [
     provideIcons({ faSolidScaleBalanced, faSolidGavel, lucideSearch ,lucideActivity,lucideGavel}) 
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('Frontend');

  logClick(event: MouseEvent) {
  console.log( {event});
}
username:string=""
myForm = new FormGroup({
    username: new FormControl('')
  });
 uploadedFiles:File[] = [];

  onFilesSelected(files: File[]) {
  console.log('Selected files:', files);
  this.uploadedFiles = [...this.uploadedFiles, ...files];
}
}
