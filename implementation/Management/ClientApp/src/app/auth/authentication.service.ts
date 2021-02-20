import {Injectable} from '@angular/core';
import {OAuthService} from 'angular-oauth2-oidc';
import {StorageService, StorageType} from './storage.service';
import {state} from '@angular/animations';
import {AuthService} from "ngx-auth";
import { HttpErrorResponse, HttpRequest } from '@angular/common/http';
import {from, Observable, of, throwError} from 'rxjs';
import {catchError, map} from "rxjs/operators";
import {TokenResponse} from "./TokenResponse";

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService implements AuthService {

  constructor(private oAuthService: OAuthService,
              private storageService: StorageService) {
  }

  isAuthorized(): Observable<boolean> {
    return of(this.oAuthService.hasValidAccessToken());
  }

  public isAuthenticated(): boolean {
    return this.oAuthService.hasValidAccessToken();
  }

  getAccessToken(): Observable<string> {
    return of(this.oAuthService.getAccessToken());
  }

  // TODO: try avoid created interface
  refreshToken(): Observable<TokenResponse> {
    return from(this.oAuthService.refreshToken()).pipe(map(res => {
      console.log(res);
      return  {
        accessToken: res.access_token,
        refreshToken: res.refresh_token
      };
      }),
      catchError(err => {
        this.logout();
        return throwError(err);
      })
    );
  }
  refreshShouldHappen(response: HttpErrorResponse, request?: HttpRequest<any>): boolean {
    return response.status === 401;
  }

  verifyRefreshToken(req: HttpRequest<any>): boolean {
  if (!this.oAuthService.tokenEndpoint) {
    return false;
  }
    return req.url.endsWith(this.oAuthService.tokenEndpoint);
  }

  public tryLoginCodeFlow(): Promise<boolean>  {
    return this.oAuthService.loadDiscoveryDocumentAndTryLogin();
  }

  public login(remember:boolean = false, tryWindows = true) : Promise<boolean> {
    if(remember) {
      this.storageService.setType(StorageType.LOCAL_STORAGE);
    } else {
      this.storageService.setType(StorageType.SESSION_STORAGE);
    }

    return this.oAuthService.loadDiscoveryDocumentAndLogin({state: tryWindows ? '' : 'no-windows'});
  }

  public logout(): void {
    this.oAuthService.logOut();
  }
}
