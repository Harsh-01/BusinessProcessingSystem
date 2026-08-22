# UI (Angular) Quick Guide

This file shows a simple Angular `ApiService` and a component that displays tasks from the API.

## Scaffold

```bash
ng new bps-ui
cd bps-ui
ng generate service services/api
ng generate component tasks
```

## Example `ApiService` (src/app/services/api.service.ts)

```ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Task { id: number; title: string; description?: string; isComplete: boolean; }

@Injectable({ providedIn: 'root' })
export class ApiService {
  private base = 'http://localhost:5000/api'; // adjust port to match API
  constructor(private http: HttpClient) {}
  getTasks(): Observable<Task[]> { return this.http.get<Task[]>(`${this.base}/tasks`); }
}
```

## Example component (src/app/tasks/tasks.component.ts)

```ts
import { Component, OnInit } from '@angular/core';
import { ApiService, Task } from '../services/api.service';

@Component({ selector: 'app-tasks', template: `
  <h3>Tasks</h3>
  <ul><li *ngFor="let t of tasks">{{t.title}}</li></ul>` })
export class TasksComponent implements OnInit {
  tasks: Task[] = [];
  constructor(private api: ApiService) {}
  ngOnInit() { this.api.getTasks().subscribe(x => this.tasks = x); }
}
```

## CORS

 - If your API is hosted at a different origin, enable CORS in the API project so the Angular dev server can call it.
