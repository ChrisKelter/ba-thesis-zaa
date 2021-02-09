import {HttpClient, HttpParams} from '@angular/common/http';
import {Inject, Injectable} from '@angular/core';
import {Observable, of, throwError} from 'rxjs';
import {map} from 'rxjs/operators';
import {User} from '../model/user';
import {ApiService} from "./api.service";
import {Paging} from "../interface/Paging";
import {Product} from "../model/product";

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
    return this.apiService.get("/user", params);
  }

  public countAll(filter?: string): Observable<number> {
    if (filter) {
      const params = new HttpParams()
        .append("filter", filter);
      return this.apiService.get("/user/count", params);
    }
    return this.apiService.get("/user/count");
  }

  public loadPaged(paging: Paging): Observable<User[]> {
    const params = new HttpParams()
      .append("Filter", paging.filter)
      .append("SortOrder", paging.sortOrder)
      .append("OrderBy", paging.sortBy)
      .append("PageNumber", String(paging.pageNumber))
      .append("PageSize", String(paging.pageSize));

    return this.apiService.get("/user/paged", params);
  }

  public create(user: User): Observable<User> {
    return this.apiService.post("/user", user);
  }

  public update(user: User): Observable<User> {
    if (user.id == null) {
      return throwError("id of user is null");
    }
    const params = new HttpParams().append("id", user.id);
    return this.apiService.put("/user", user, params);
  }

  public remove(user: User): Observable<any>{
    if (user.id == null) {
      return throwError("id of user is null");
    }

    const params = new HttpParams().append("id", user.id);
    return this.apiService.delete("/user", params);
  }
}
