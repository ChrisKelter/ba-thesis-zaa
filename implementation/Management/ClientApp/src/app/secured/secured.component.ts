import { Component, OnInit } from '@angular/core';
import {AuthenticationService} from "../auth/authentication.service";
import {OAuthService, OAuthStorage} from "angular-oauth2-oidc";
import {User} from "../data/model/user";
import {Router} from "@angular/router";

@Component({
  selector: 'app-secured',
  templateUrl: './secured.component.html',
  styleUrls: ['./secured.component.css']
})
export class SecuredComponent implements OnInit {
  currentUser: User;

  constructor(private authenticationService: AuthenticationService,
              private router: Router) {
    this.currentUser = new User();
    this.currentUser.firstName = "Max";
    this.currentUser.lastName = "Mustermann";
  }

  ngOnInit(): void {

  }

  doLogout(): void {
    this.authenticationService.logout();
    this.router.navigate(['login']).finally();
  }

}
