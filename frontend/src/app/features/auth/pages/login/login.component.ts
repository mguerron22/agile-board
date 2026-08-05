import { Component, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../../../core/auth/auth.service';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { AppRoutes } from '../../../../core/constants/app-routes';

@Component({
    selector: 'app-login',
    templateUrl: './login.component.html',
    styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
    readonly loading = signal(false);
    readonly errorMessage = signal<string | null>(null);

    readonly form = this.formBuilder.group({
        email: this.formBuilder.control('', [Validators.required, Validators.email]),
        password: this.formBuilder.control('', [Validators.required])
    });

    constructor(
        private readonly formBuilder: NonNullableFormBuilder,
        private readonly authService: AuthService,
        private readonly apiError: ApiErrorService,
        private readonly router: Router,
        private readonly route: ActivatedRoute
    ) {}

    ngOnInit(): void {
        if (this.authService.isAuthenticated()) {
            void this.router.navigate([AppRoutes.projects]);
        }
    }

    get email() {
        return this.form.controls.email;
    }

    get password() {
        return this.form.controls.password;
    }

    submit(): void {
        this.errorMessage.set(null);

        if (this.form.invalid || this.loading()) {
            this.form.markAllAsTouched();
            return;
        }

        this.loading.set(true);
        this.form.disable();

        this.authService.login(this.form.getRawValue()).subscribe({
            next: () => {
                const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? AppRoutes.projects;
                void this.router.navigateByUrl(returnUrl);
            },
            error: (error: unknown) => {
                const normalized = this.apiError.normalize(error);
                // Mensaje genérico: no se revela si falló el correo o la contraseña.
                this.errorMessage.set(
                    normalized.isNetworkError ? normalized.detail : 'Correo o contraseña incorrectos.'
                );
                this.loading.set(false);
                this.form.enable();
            }
        });
    }
}
