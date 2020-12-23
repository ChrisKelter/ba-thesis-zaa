import { Component, OnInit } from '@angular/core';
import {OAuthService} from 'angular-oauth2-oidc';
import {authConfig} from '../oauth.config';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {

  constructor(private oauthService: OAuthService) { }

  ngOnInit(): void {
    this.oauthService.configure(authConfig);
    console.log('loaded');
  }

  async login(): Promise<void> {
    console.log('login start');

    console.log("token before:", this.oauthService.getAccessToken());
    this.oauthService.initLoginFlow();
    console.log("token after:", this.oauthService.getAccessToken());


    console.log('login started');
  }

}
