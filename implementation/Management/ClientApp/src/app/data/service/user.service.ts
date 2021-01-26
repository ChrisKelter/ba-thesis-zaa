import {HttpClient, HttpParams} from '@angular/common/http';
import {Inject, Injectable} from '@angular/core';
import {Observable, of} from 'rxjs';
import {map} from 'rxjs/operators';
import {User} from '../model/user';
import {ApiService} from "./api.service";

@Injectable({
  providedIn: 'root'
})
export class UserService {

  constructor(private apiService: ApiService) { }

  public all(): Observable<User[]> {
    return this.apiService.get("/api/user");
  }

  public load(ID: string): Observable<User> {
    const params = new HttpParams().append("id", ID);
    return this.apiService.get("/api/user", params);
  }

  public create(user: User): Observable<User> {
    return this.apiService.post("/api/user", user);
  }

  public update(user: User): Observable<User> {
    const params = new HttpParams().append("id", user.id);
    return this.apiService.put("/api/user", user);
  }

  public remove(user: User): Observable<any>{
    const params = new HttpParams().append("id", user.id);
    return this.apiService.delete("/api/user", params);
  }
}
