import { HttpClient, HttpParams } from '@angular/common/http';
import { Inject, Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { map } from 'rxjs/operators';
import { User } from '../model/user';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  constructor(private httpClient: HttpClient, @Inject('BASE_URL') private baseUrl: string) { }

  userByID(ID: number): Observable<User> {
    const params = new HttpParams();
    params.set('id', String(ID));
    return this.httpClient.get<User>(this.baseUrl + 'api/user', { params }).pipe(map(
      res => { return res },
        (error: any) => {
        console.log(error);
        return of(new User()); // empty user
      }
     ));
  }

  allUsers(): Observable<User[]> {
    return this.httpClient.get<User[]>(this.baseUrl + 'api/user').pipe(map((res: User[]) => {
      return res;
    },
        (error: any) => {
        console.error(error);
        return of(new Array<User>()); // empty user
      }));
  }
}
