import {Injectable} from '@angular/core';
import {OAuthService} from 'angular-oauth2-oidc';
import {StorageService, StorageType} from './storage.service';
import {state} from '@angular/animations';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {

  constructor(private oAuthService: OAuthService,
              private storageService: StorageService) {
  }

  public tryLoginCodeFlow(): Promise<boolean> {
    return this.oAuthService.loadDiscoveryDocumentAndTryLogin();
  }

  public isAuthenticated(): boolean {
    return this.oAuthService.hasValidAccessToken();
  }

  public login(remember: boolean = false, tryWindows = true): Promise<boolean> {
    if (remember) {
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
