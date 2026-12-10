// One entry of a <select> : the real value bound to the form field (id, enum name, null...) and its display text.
export interface SelectOption<T> {
    value: T;
    label: string;
}
