import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, switchMap } from 'rxjs';
@Injectable({providedIn:'root'})
export class AuthService {
  private http=inject(HttpClient); private readonly base='/api/auth';
  csrf(): Observable<unknown> { return this.http.get(`${this.base}/csrf`); }
  login(username:string,password:string): Observable<{username:string}> { return this.csrf().pipe(switchMap(()=>this.http.post<{username:string}>(`${this.base}/login`,{username,password}))); }
  me(): Observable<{username:string}> { return this.http.get<{username:string}>(`${this.base}/me`); }
  logout(): Observable<unknown> { return this.http.post(`${this.base}/logout`,{}); }
}
