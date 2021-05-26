import {Injectable} from '@angular/core';
import {OAuthService} from 'angular-oauth2-oidc';
import {StorageService, StorageType} from './storage.service';
import {AuthService} from 'ngx-auth';
import {HttpErrorResponse, HttpRequest} from '@angular/common/http';
import {from, Observable, of, throwError} from 'rxjs';
import {catchError, map} from 'rxjs/operators';
import {TokenResponse} from './TokenResponse';
import {User} from '../data/model/user';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService implements AuthService {

  constructor(private oAuthService: OAuthService,
              private storageService: StorageService) {
  }

  getCurrentUser(): User{
    const claims: any = this.oAuthService.getIdentityClaims();
    const user = new User();
    user.id = claims.sub;
    user.lastName = claims.family_name;
    user.firstName = claims.given_name;
    user.username = claims.nickname;
    return user;
  }

  isAuthorized(): Observable<boolean> {
    return of(!!this.oAuthService.getRefreshToken());
  }

  getAccessToken(): Observable<string> {
    return of(this.oAuthService.getAccessToken());
  }

  // TODO: try avoid created interface
  refreshToken(): Observable<TokenResponse> {
    return from(this.oAuthService.refreshToken()).pipe(map(res => {
        return {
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
    return this.oAuthService.getAccessTokenExpiration() < Date.now() || response.status === 401;
  }

  verifyRefreshToken(req: HttpRequest<any>): boolean {
    if (!this.oAuthService.tokenEndpoint) {
      return false;
    }
    return req.url.endsWith(this.oAuthService.tokenEndpoint);
  }

  public tryLoginCodeFlow(): Promise<boolean> {
    return this.oAuthService.loadDiscoveryDocumentAndTryLogin();
  }

  public login(remember: boolean = false, tryWindows = true): Promise<boolean> {
    if (remember) {
      this.storageService.setType(StorageType.LOCAL_STORAGE);
    } else {
      this.storageService.setType(StorageType.SESSION_STORAGE);
    }

    tryWindows ? this.enableWinAuth() : this.disableWinAuth();

    return this.oAuthService.loadDiscoveryDocumentAndLogin();
  }

  public loadDiscoveryDocument(): void {
    this.oAuthService.loadDiscoveryDocument().then();
  }

  public logout(): void {
    this.oAuthService.logOut();
  }

  private enableWinAuth(): void {
    const scope = this.oAuthService.scope ?? '';
    if (!scope.includes('windows_auth')) {
      this.oAuthService.scope = scope + ' windows_auth';
    }
  }

  private disableWinAuth(): void {
    this.oAuthService.scope = this.oAuthService.scope?.replace('windows_auth', '');
  }
}
