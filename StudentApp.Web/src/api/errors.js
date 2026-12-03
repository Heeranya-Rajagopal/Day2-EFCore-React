// Turns an Axios error into a short message that is safe to show to the user.
export function getErrorMessage(error, fallback = 'Something went wrong. Please try again.') {
  if (error && error.response) {
    const data = error.response.data;
    if (data && typeof data.message === 'string' && data.message) {
      return data.message;
    }
    if (error.response.status === 401) {
      return 'Your session has expired. Please log in again.';
    }
    if (error.response.status === 403) {
      return 'You do not have permission to do that.';
    }
    return fallback;
  }
  if (error && error.request) {
    return 'Cannot reach the server. Make sure the website is running and try again.';
  }
  return fallback;
}
