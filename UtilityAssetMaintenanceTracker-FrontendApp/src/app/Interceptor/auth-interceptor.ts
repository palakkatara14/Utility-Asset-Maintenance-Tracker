import { HttpInterceptorFn } from '@angular/common/http';  //you do not need to pass token in every component just pass it here and use 

export const authInterceptor: HttpInterceptorFn = (req, next) => { //request jo server ko bhejrhe h aur next next mive krne ke liye

  const token = localStorage.getItem('token');

  if (token) {
    const clonedReq = req.clone({   //angular directly request mei change nhi krta isliye wo clone krke request ki ek xerox copy bnata h
      setHeaders: {
        Authorization: `Bearer ${token}`

      }
    });

    console.log("Interceptor running");
    console.log(localStorage.getItem('token'));

    return next(clonedReq);  //send cloned repo on server with token
  }

  return next(req);  //otherwise send request agian
};
