import {Component, Inject, OnInit} from '@angular/core';
import {FormBuilder, FormGroup, Validators} from '@angular/forms';
import {CustomErrorStateMatcher} from '../../../CustomErrorStateMatcher';
import {User} from '../../../data/model/user';
import {UserService} from '../../../data/service/user.service';
import {MatSnackBar} from '@angular/material/snack-bar';
import {MAT_DIALOG_DATA, MatDialogRef} from '@angular/material/dialog';

export interface UserDialogData {
  isNew: boolean;
  user?: User;
}

@Component({
  selector: 'app-manage-user-dialog',
  templateUrl: './manage-user-dialog.component.html',
  styleUrls: ['./manage-user-dialog.component.css']
})

export class ManageUserDialogComponent implements OnInit {
  formGroup: FormGroup;
  errorMatcher = new CustomErrorStateMatcher();
  snackBarConfig = {
    duration: 3000
  };

  constructor(private formBuilder: FormBuilder,
              private userService: UserService,
              private snackBar: MatSnackBar,
              private dialogRef: MatDialogRef<ManageUserDialogComponent>,
              @Inject(MAT_DIALOG_DATA) public dialogData: UserDialogData) {
    this.formGroup = formBuilder.group({
      username: [undefined, Validators.required],
      firstName: [undefined, Validators.required],
      lastName: [undefined, Validators.required],
      email: [undefined, Validators.compose([Validators.email, Validators.required])],
      password: [undefined, Validators.compose([dialogData.isNew ? Validators.required : undefined])]
    });

    if (!this.dialogData.isNew && this.dialogData.user) {
      this.formGroup.patchValue(this.dialogData.user);
    }
  }

  ngOnInit(): void {
  }

  doSave(): void {
    this.formGroup.disable();
    const tmpUser = new User();
    tmpUser.username = this.formGroup.get('username')?.value;
    tmpUser.firstName = this.formGroup.get('firstName')?.value;
    tmpUser.lastName = this.formGroup.get('lastName')?.value;
    tmpUser.email = this.formGroup.get('email')?.value;
    tmpUser.password = this.formGroup.get('password')?.value;

    if (this.dialogData.isNew) {
      this.doCreate(tmpUser);
    } else {
      tmpUser.id = this.dialogData.user?.id;
      this.doUpdate(tmpUser);
    }
  }

  doCreate(newUser: User): void {
    this.userService.create(newUser).subscribe(success => {
      this.snackBar.open('Benutzer wurde erfolgreich hinzugefügt', '', this.snackBarConfig);
      this.dialogRef.close(true);
    }, error => {
      this.snackBar.open('Fehler: ' + error.error.description, '', this.snackBarConfig);
      this.formGroup.reset();
      this.formGroup.enable();
    });
  }

  doUpdate(updateUser: User): void {
    this.userService.update(updateUser).subscribe(success => {
      this.snackBar.open('Benutzer wurde erfolgreich geändert', '', this.snackBarConfig);
      this.dialogRef.close(true);
    }, error => {
      this.snackBar.open('Fehler: ' + error.error.description, '', this.snackBarConfig);
      if (this.dialogData.user !== undefined) {
        this.formGroup.patchValue(this.dialogData.user);
      }
      this.formGroup.enable();
    });
  }

}
