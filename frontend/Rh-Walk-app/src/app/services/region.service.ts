import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class CompanyService {
  private apiUrl = 'https://localhost:44376/api/Companys'; // Adjust as needed

  constructor(private http: HttpClient) {}

  getAllCompanys(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getCompanyById(id: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  addCompany(Company: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, Company);
  }

  updateCompany(id: string, Company: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, Company);
  }

  deleteCompany(id: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
