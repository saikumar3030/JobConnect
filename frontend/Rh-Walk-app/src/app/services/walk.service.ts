import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class JobService {
  private apiUrl = 'https://localhost:44376/api/Jobs'; // Adjust your base URL

  constructor(private http: HttpClient) {}

  getAllJobs(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getJobById(id: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  addJob(Job: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, Job);
  }

  updateJob(id: string, Job: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, Job);
  }

  deleteJob(id: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
