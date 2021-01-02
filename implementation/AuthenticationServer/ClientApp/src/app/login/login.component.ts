import {Component, OnInit} from '@angular/core';
import {OAuthService} from 'angular-oauth2-oidc';
import {authConfig} from '../oauth.config';
import {Router} from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {

  constructor(private oAuthService: OAuthService, private router: Router) {
  }

  ngOnInit(): void {
    this.oAuthService.configure(authConfig);
    if (this.oAuthService.hasValidAccessToken()) {
      this.router.navigate(['/'], {replaceUrl: true});
    } else {
      this.oAuthService.tryLoginCodeFlow();
    }
  }

  login(): void {
    this.oAuthService.initLoginFlow();
  }

}
