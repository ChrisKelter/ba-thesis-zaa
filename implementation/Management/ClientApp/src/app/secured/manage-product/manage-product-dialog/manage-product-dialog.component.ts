import {Component, Inject, OnInit} from '@angular/core';
import {User} from '../../../data/model/user';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormControl,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';
import {UserService} from '../../../data/service/user.service';
import {MatSnackBar} from '@angular/material/snack-bar';
import {MAT_DIALOG_DATA, MatDialogRef} from '@angular/material/dialog';
import {ProductService} from '../../../data/service/product.service';
import {Product} from '../../../data/model/product';
import {CustomErrorStateMatcher} from '../../../CustomErrorStateMatcher';


export interface ProductDialogData {
  isNew: boolean;
  product?: Product;
}


@Component({
  selector: 'app-manage-product-dialog',
  templateUrl: './manage-product-dialog.component.html',
  styleUrls: ['./manage-product-dialog.component.css']
})
export class ManageProductDialogComponent implements OnInit {
  formGroup: FormGroup;
  errorMatcher = new CustomErrorStateMatcher();
  snackBarConfig = {
    duration: 3000
  };

  constructor(private formBuilder: FormBuilder,
              private productService: ProductService,
              private snackBar: MatSnackBar,
              private dialogRef: MatDialogRef<ManageProductDialogComponent>,
              @Inject(MAT_DIALOG_DATA) public dialogData: ProductDialogData) {
    this.formGroup = this.formBuilder.group({
      name: [undefined, Validators.required],
      clientID: [undefined],
      redirectUris: this.formBuilder.array([])
    });

    if (!this.dialogData.isNew && this.dialogData.product) {
      this.formGroup.patchValue(this.dialogData.product);
      this.dialogData.product.redirectUris.forEach(u => this.addUri(u));
    } else {
      this.addUri();
    }
  }

  ngOnInit(): void {
  }

  public get redirectUrisFormControlArray(): FormArray {
    return this.formGroup.get('redirectUris') as FormArray;
  }

  public get redirectUrisFormControlArrayLength(): number {
    return this.redirectUrisFormControlArray.length;
  }

  public redirectUriFormControlAt(index: number): FormControl {
    return this.redirectUrisFormControlArray.controls[index] as FormControl;
  }

  redirectUriValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
    const value: string = control.value;
    if (value.startsWith('http://')) {
      return {url: 'Insecure http not allowed'};
    } else if (!value.includes('://')) {
      return {url: 'Invalid schema'};
    } else if (value.trim().length < 1){
      return {url: 'required'};
    }else {
      return null;
    }
  }

  public addUri(value?: string): void {
    const formControl = new FormControl(value);
    formControl.setValidators(Validators.compose([Validators.required, this.redirectUriValidator]));
    this.redirectUrisFormControlArray.push(formControl);
  }

  public removeUri(index: number): void {
    this.redirectUrisFormControlArray.removeAt(index);
  }

  public doSave(): void {
    const tmpProduct = new Product();
    tmpProduct.name = this.formGroup.get('name')?.value;
    tmpProduct.redirectUris = this.formGroup.get('redirectUris')?.value;

    if (this.dialogData.isNew) {
      this.doCreateProduct(tmpProduct);
    } else {
      tmpProduct.id = this.dialogData.product?.id;
      this.doUpdateProduct(tmpProduct);
    }
  }

  private doCreateProduct(product: Product): void {
    this.productService.create(product).subscribe(success => {
      this.snackBar.open('Neues Produkt erfolgreich angelegt', '', this.snackBarConfig);
      this.dialogRef.close(true);
    }, error => {
      this.snackBar.open('Fehler: Speichern fehlgeschlagen', '', this.snackBarConfig);
    });
  }

  private doUpdateProduct(product: Product): void {
    this.productService.update(product).subscribe(success => {
      this.snackBar.open('Produkt erfolgreich aktualisiert', '', this.snackBarConfig);
      this.dialogRef.close(true);
    }, error => {
      this.snackBar.open('Fehler: Speichern fehlgeschlagen', '', this.snackBarConfig);
    });
  }
}
