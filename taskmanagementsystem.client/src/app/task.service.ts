import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Task } from './task';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private apiUrl = 'https://localhost:7152/api/Task';

  constructor(private http: HttpClient) { }

  getTasks(): Observable<Task[]> {
    return this.http.get<Task[]>(this.apiUrl);
  }

  addTask(task: { title: string; description: string }): Observable<Task> {
    const newTask = { ...task, isCompleted: false };
    return this.http.post<Task>(this.apiUrl, newTask);
  }

  updateTask(task: Task): Observable<any> {
    return this.http.put(`${this.apiUrl}`, task);
  }

  deleteTask(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
