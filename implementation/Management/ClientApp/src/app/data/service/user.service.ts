import {HttpClient, HttpParams} from '@angular/common/http';
import {Inject, Injectable} from '@angular/core';
import {Observable, of, throwError} from 'rxjs';
import {map} from 'rxjs/operators';
import {User} from '../model/user';
import {ApiService} from './api.service';
import {Paging} from '../interface/Paging';
import {Product} from '../model/product';
import {PagingResponse} from '../interface/PagingResponse';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  constructor(private apiService: ApiService) { }

  public all(): Observable<User[]> {
    return this.apiService.get('/user');
  }

  public load(ID: string): Observable<User> {
    const params = new HttpParams().append('id', ID);
    return this.apiService.get('/user', params);
  }

  public countAll(filter?: string): Observable<number> {
    if (filter) {
      const params = new HttpParams()
        .append('filter', filter);
      return this.apiService.get('/user/count', params);
    }
    return this.apiService.get('/user/count');
  }

  public loadPaged(paging: Paging): Observable<PagingResponse<User>> {
    const params = new HttpParams()
      .append('Filter', paging.filter)
      .append('SortOrder', paging.sortOrder)
      .append('OrderBy', paging.sortBy)
      .append('PageNumber', String(paging.pageNumber))
      .append('PageSize', String(paging.pageSize));

    return this.apiService.get('/user/paged', params);
  }

  public products(user: User): Observable<Product[]> {
    if (!user.id) {
      return throwError('Id of user is null | undefined');
    }

    return this.apiService.get('/user/products/' + user.id);
  }

  public create(user: User): Observable<User> {
    return this.apiService.post('/user', user);
  }

  public update(user: User): Observable<User> {
    if (user.id == null) {
      return throwError('id of user is null');
    }
    return this.apiService.put('/user/' + user.id, user);
  }

  public assignProducts(user: User, products: Product[]): Observable<User> {
    if (user.id == null) {
      return throwError('id of user is null');
    }
    const productIds = products.map(p => p.id);
    return this.apiService.put('/user/products/' + user.id, productIds);
  }

  public remove(user: User): Observable<any>{
    if (user.id == null) {
      return throwError('id of user is null');
    }
    return this.apiService.delete('/user/' + user.id);
  }

  public current(): Observable<User> {
    return this.apiService.get<User>('/user/current');
  }
}
