import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

type ButtonVariant =
  | 'primary'
  | 'edit'
  | 'back'
  | 'teal'
  | 'outline'
  | 'text'
  | 'danger'
  | 'success'
  | 'download'
  | 'gold'
  | 'create'
  | 'close'
  | 'send';

type ButtonSize = 'sm' | 'md' | 'lg';

@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './button.html',
  styleUrl: './button.css',
})
export class Button {
  @Input() variant: ButtonVariant = 'primary';

  @Input() size: ButtonSize = 'md';

  @Input() disabled = false;

  @Input() loading = false;

  @Input() fullWidth = false;

  @Input() type: 'button' | 'submit' | 'reset' = 'button';

  @Input() leftIcon?: string;

  @Input() rightIcon?: string;

  @Output() clicked = new EventEmitter<MouseEvent>();

  get classes() {
    return {
      btn: true,

      [`btn-${this.variant}`]: true,

      [`btn-${this.size}`]: true,

      'btn-full': this.fullWidth,

      'btn-loading': this.loading,
    };
  }

  onButtonClick(event: MouseEvent) {
    if (this.disabled || this.loading) return;

    this.clicked.emit(event);
  }
}

/*
How use it :


      <app-button
        variant="edit"
        [fullWidth]="true"
        [loading]="isloading()"
        [disabled]="isloading()"
        (clicked)="editData()"
      >
        @if (!isloading()) {
          <ng-icon name="lucideSparkles"></ng-icon>
          <span> تعديل البيانات </span>
        } @else {
          <span> جاري تعديل البيانات... </span>
        }
      </app-button>

      
1- Primary
<app-button> Save </app-button>

2- Outline
<app-button variant="outline"> Cancel</app-button>

3- Submit
<app-button type="submit">Login </app-button>

4- Large
<app-button size="lg">Create Document </app-button>

5- Small
<app-button size="sm"> Edit </app-button>

6- Full Width
<app-button fullWidth> Continue </app-button>

7- Loading
<app-button [loading]="isSaving"> Saving... </app-button>

8- Left Icon
<app-button leftIcon="fa-solid fa-download"> Download </app-button>

9- Right Icon
<app-button rightIcon="fa-solid fa-arrow-left"> Next </app-button>

10- Danger
<app-button variant="danger"> Delete </app-button>

11- Success
<app-button variant="success"> Done </app-button>


*/
