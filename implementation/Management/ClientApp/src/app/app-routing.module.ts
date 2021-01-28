import {NgModule} from '@angular/core';
import {RouterModule, Routes} from '@angular/router';
import {ManageProductComponent} from "./secured/manage-product/manage-product.component";
import {LoginComponent} from "./login/login.component";
import {SecuredComponent} from "./secured/secured.component";
import {AuthGuard} from "./auth/auth.guard";
import {ManageUserComponent} from "./secured/manage-user/manage-user.component";
import {ProtectedGuard, PublicGuard} from "ngx-auth";

const routes: Routes = [
  /*{path: '', component: HomeComponent, pathMatch: 'full'},
  {path: 'login', component: LoginComponent},
  {path: 'fetch-data-db', component: UsersDbComponent},*/

  {path: '', redirectTo: 'secured/manage-products', pathMatch: 'full', canActivate: [ProtectedGuard]},
  {path: 'login', component: LoginComponent, canActivate: [PublicGuard]},
  {path: 'secured', component: SecuredComponent, canActivate: [ProtectedGuard], children: [
      {path: 'manage-products', component: ManageProductComponent},
      {path: 'manage-users', component: ManageUserComponent}
    ]}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
