import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-radio',
  imports: [CommonModule,FormsModule],
  templateUrl: './radio.html',
  styleUrl: './radio.css',
})
export class Radio {
  @Input() name = 'radio-group';
  @Input() value!: string;
  @Input() selectedValue!: string;
  @Input() disabled = false;

  @Output() selectedValueChange = new EventEmitter<string>();
  @Output() onChange = new EventEmitter<string>();
}
