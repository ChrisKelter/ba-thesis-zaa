import {Injectable} from '@angular/core';
import {OAuthService} from "angular-oauth2-oidc";
import {authConfig} from '../oauth.config';
import {StorageService, StorageType} from "./storage.service";

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {

  constructor(private oAuthService: OAuthService,
              private storageService: StorageService) {
    //may do not need because of providing in app.module: this.oAuthService.configure(authConfig);
  }

  public tryLoginCodeFlow(): void {
    this.oAuthService.tryLoginCodeFlow();
  }

  public isAuthenticated(): boolean {
    return this.oAuthService.hasValidAccessToken();
  }

  public login(remember:boolean = false) {
    if(remember) {
      this.storageService.setType(StorageType.LOCAL_STORAGE);
    } else {
      this.storageService.setType(StorageType.SESSION_STORAGE);
    }

    this.oAuthService.initLoginFlow();
  }

  public logout() {
    this.oAuthService.logOut();
  }
}
