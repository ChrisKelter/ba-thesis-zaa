import { Injectable } from '@angular/core';
import {HttpClient, HttpParams} from '@angular/common/http';
import {Observable} from 'rxjs';
import {environment as env} from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  constructor(private http: HttpClient) { }

  public get<T>(endpoint: string, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.get<T>(env.apiServer + endpoint, {params});
    }
    return this.http.get<T>(env.apiServer + endpoint);
  }

  public put<T>(endpoint: string, body: any, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.put<T>(env.apiServer + endpoint, body, {params});
    }
    return this.http.put<T>(env.apiServer + endpoint, body);
  }

  public post<T>(endpoint: string, body: any, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.post<T>(env.apiServer + endpoint, body, {params});
    }
    return this.http.post<T>(env.apiServer + endpoint, body);
  }

  public delete<T>(endpoint: string, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.delete<T>(env.apiServer + endpoint, {params});
    }
    return this.http.delete<T>(env.apiServer + endpoint);
  }
}
