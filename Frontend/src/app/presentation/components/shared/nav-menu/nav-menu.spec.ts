import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NavMenu } from './nav-menu';

@Component({
  imports: [NavMenu],
  template: `<app-nav-menu label="Stock"><a href="#">Articles</a></app-nav-menu>`,
})
class TestHost {}

describe('NavMenu', () => {
  let fixture: ComponentFixture<TestHost>;
  let host: HTMLElement;
  let toggle: HTMLButtonElement;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TestHost],
    }).compileComponents();

    fixture = TestBed.createComponent(TestHost);
    await fixture.whenStable();
    host = fixture.nativeElement.querySelector('app-nav-menu');
    toggle = host.querySelector('button.toggle') as HTMLButtonElement;
  });

  it('should be closed at first', () => {
    expect(host.classList).not.toContain('open');
    expect(toggle.getAttribute('aria-expanded')).toBe('false');
    expect(host.querySelector('nav')?.getAttribute('aria-label')).toBe('Stock');
  });

  it('should open and close when the button is clicked', async () => {
    toggle.click();
    await fixture.whenStable();
    expect(host.classList).toContain('open');
    expect(toggle.getAttribute('aria-expanded')).toBe('true');

    toggle.click();
    await fixture.whenStable();
    expect(host.classList).not.toContain('open');
  });

  it('should close when a link is clicked', async () => {
    toggle.click();
    await fixture.whenStable();
    (host.querySelector('a') as HTMLAnchorElement).dispatchEvent(
      new MouseEvent('click', { bubbles: true, cancelable: true }),
    );
    await fixture.whenStable();
    expect(host.classList).not.toContain('open');
  });

  it('should close on Escape and focus the button', async () => {
    toggle.click();
    await fixture.whenStable();
    host.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape', bubbles: true }));
    await fixture.whenStable();
    expect(host.classList).not.toContain('open');
    expect(document.activeElement).toBe(toggle);
  });
});
