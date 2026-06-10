import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-tag',
  imports: [],
  templateUrl: './tag.html',
  styleUrl: './tag.css',
})
export class Tag {
  @Input() type: 'active' | 'pending' | 'overdue' | 'ai' = 'active';
}
