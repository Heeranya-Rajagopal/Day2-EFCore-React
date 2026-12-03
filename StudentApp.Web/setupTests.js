import '@testing-library/jest-dom';

// jsdom does not implement scrolling; the page calls it when you press Edit.
window.scrollTo = jest.fn();
