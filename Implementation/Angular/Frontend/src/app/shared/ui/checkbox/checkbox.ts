import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-checkbox',
  imports: [CommonModule, FormsModule],
  templateUrl: './checkbox.html',
  styleUrl: './checkbox.css',
})
export class Checkbox {
  @Input() checked = false;
  @Input() disabled = false;

  @Output() checkedChange = new EventEmitter<boolean>();
  @Output() onChange = new EventEmitter<boolean>();

  // Two-way binding support
  // ngOnChanges() {
  //   if (this.checked !== undefined) {
  //     this.checkedChange.emit(this.checked);
  //   }
  // }
}
