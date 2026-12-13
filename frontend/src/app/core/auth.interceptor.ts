import { HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
export const authInterceptor: HttpInterceptorFn = (req,next) => next(req.clone({withCredentials:true})).pipe(catchError(error=>throwError(()=>error)));
