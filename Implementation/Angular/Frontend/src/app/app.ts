import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { faSolidGavel, faSolidScaleBalanced } from '@ng-icons/font-awesome/solid';
import { lucideActivity, lucideGavel, lucideSearch } from '@ng-icons/lucide';
import { ExternalLogin } from './features/auth/components/external-login/external-login';
import { Button } from './shared/ui/button/button';
import { Card } from './shared/ui/card/card';
import { Checkbox } from './shared/ui/checkbox/checkbox';
import { FileUpload } from './shared/ui/file-upload/file-upload';
import { InputComponent } from './shared/ui/input-component/input-component';
import { Progress } from './shared/ui/progress/progress';
import { Radio } from './shared/ui/radio/radio';
import { Tag } from './shared/ui/tag/tag';
import { Login   } from './features/auth/components/login/login';
@Component({
  selector: 'app-root',
  imports: [
    NgIconComponent,
    RouterOutlet,
    Button,
    Tag,
    Card,
    InputComponent,
    Checkbox,
    Radio,
    Progress,
    FileUpload,
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    Login,
  ],
  providers: [
    provideIcons({ faSolidScaleBalanced, faSolidGavel, lucideSearch, lucideActivity, lucideGavel }),
  ],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('Frontend');

  logClick(event: MouseEvent) {
    console.log({ event });
  }
  username: string = '';
  myForm = new FormGroup({
    username: new FormControl(''),
  });
  uploadedFiles: File[] = [];

  onFilesSelected(files: File[]) {
    console.log('Selected files:', files);
    this.uploadedFiles = [...this.uploadedFiles, ...files];
  }
}
