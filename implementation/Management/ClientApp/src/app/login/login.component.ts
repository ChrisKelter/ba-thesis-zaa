import { Component, OnInit } from '@angular/core';
import {AuthenticationService} from "../auth/authentication.service";
import {Router} from "@angular/router";

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {

  constructor(private authService: AuthenticationService,
              private router: Router) { }

  ngOnInit(): void {
    this.goToSecuredOrTryLoginCodeFlow();
  }

  private goToSecuredOrTryLoginCodeFlow(): void {
    if (this.authService.isAuthenticated()) {
      this.router.navigate(['/secured'], {replaceUrl: true});
    } else {
      this.authService.tryLoginCodeFlow();
    }
  }

}
