import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';
import { LoginComponent } from './features/auth/login.component';
import { ProductosComponent } from './features/products/productos.component';
export const routes:Routes=[{path:'login',component:LoginComponent},{path:'productos',component:ProductosComponent,canActivate:[authGuard]},{path:'',pathMatch:'full',redirectTo:'productos'},{path:'**',redirectTo:'productos'}];
