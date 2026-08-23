import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from './services/api.service';
import { Task } from './task.model';

@Component({
  selector: 'bps-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  private readonly api = inject(ApiService);
  tasks: Task[] = [];
  loading = true;
  error = '';

  ngOnInit(): void {
    this.api.getTasks().subscribe({
      next: (tasks) => { this.tasks = tasks; this.loading = false; },
      error: () => { this.error = 'The API is unavailable. Start the API and try again.'; this.loading = false; }
    });
  }
}
