import { Injectable } from '@angular/core';
import {HttpClient, HttpParams} from "@angular/common/http";
import {Observable} from "rxjs";

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  constructor(private http: HttpClient) { }

  public get<T>(endpoint: string, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.get<T>(endpoint, {params});
    }
    return this.http.get<T>(endpoint);
  }

  public put<T>(endpoint: string, body:any, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.put<T>(endpoint, body,{params});
    }
    return this.http.put<T>(endpoint, body);
  }

  public post<T>(endpoint: string, body:any, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.post<T>(endpoint, body,{params});
    }
    return this.http.post<T>(endpoint, body);
  }

  public delete<T>(endpoint: string, params?: HttpParams): Observable<T> {
    if (params) {
      return this.http.delete<T>(endpoint, {params});
    }
    return this.http.delete<T>(endpoint);
  }
}
