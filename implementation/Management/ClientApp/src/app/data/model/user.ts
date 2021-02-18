import {Product} from "./product";

export class User {
  id?: string;
  username: string = '';
  email: string = '';
  firstName: string = '';
  lastName: string = '';
  password?: string;
  createObjectDateTime?: Date | undefined;
  updateObjectDateTime?: Date | undefined;
}
