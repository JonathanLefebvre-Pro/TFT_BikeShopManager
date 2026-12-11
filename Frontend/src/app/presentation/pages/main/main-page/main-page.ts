import { AuthService } from '@/app/infrastructure/services/auth/auth-service';
import {
  afterNextRender,
  Component,
  DestroyRef,
  ElementRef,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NavMenu } from '@components/shared/nav-menu/nav-menu';

@Component({
  imports: [NavMenu, RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-main-page',
  styleUrl: './main-page.scss',
  templateUrl: './main-page.html',
})
export class MainPage {
  protected readonly title = signal('BikeShopManager');
  protected readonly authService = inject(AuthService);
  protected readonly destroyRef = inject(DestroyRef);

  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly navMenu = viewChild.required(NavMenu, { read: ElementRef<HTMLElement> });

  constructor() {
    // The tab menus of the section pages stick just under the main menu : its height, which changes
    // with the breakpoints and when the mobile menu opens, is given to them in `--main-nav-height`.
    afterNextRender(() => {
      const navMenu = this.navMenu().nativeElement;
      const observer = new ResizeObserver(() => {
        this.host.nativeElement.style.setProperty(
          '--main-nav-height',
          `${navMenu.getBoundingClientRect().height}px`,
        );
      });
      observer.observe(navMenu);
      this.destroyRef.onDestroy(() => observer.disconnect());
    });
  }

  protected onLogout(event: Event) {
    event.preventDefault();
    this.authService.logout().pipe(takeUntilDestroyed(this.destroyRef)).subscribe();
  }
}
