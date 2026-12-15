import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ErrorHandlerPage } from './error-handler-page';

describe('ErrorHandlerPage', () => {
  let component: ErrorHandlerPage;
  let fixture: ComponentFixture<ErrorHandlerPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ErrorHandlerPage],
      providers: [provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(ErrorHandlerPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display a generic message without the reason of the error', () => {
    const element: HTMLElement = fixture.nativeElement;
    expect(element.querySelector('h1')?.textContent).toContain('Page unavailable');
    expect(element.textContent).not.toMatch(/role|permission|allowed|exist|forbidden|denied/i);
  });

  it('should link back to the home page', () => {
    const link: HTMLAnchorElement | null = fixture.nativeElement.querySelector('a.home-button');
    expect(link?.getAttribute('href')).toBe('/main');
  });
});
