import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import StudentsPage, { marksClass, validateStudent } from '../components/StudentsPage';
import * as studentApi from '../api/studentApi';

jest.mock('../api/studentApi');

const teacher = { token: 't', name: 'Demo Teacher', email: 'teacher@demo.com', role: 'Teacher' };
const student = { token: 't', name: 'Demo Student', email: 'student@demo.com', role: 'Student' };

const sample = [
  { id: 1, name: 'Asha Raman', course: 'Data Science', marks: 92 },
  { id: 2, name: 'Karthik S', course: 'Cloud Computing', marks: 71 },
  { id: 3, name: 'Meena Iyer', course: 'Cyber Security', marks: 45 }
];

beforeEach(() => {
  jest.clearAllMocks();
  studentApi.getStudents.mockResolvedValue(sample.map((s) => ({ ...s })));
});

describe('helpers', () => {
  test.each([
    [100, 'm-high'],
    [85, 'm-high'],
    [84, 'm-mid'],
    [60, 'm-mid'],
    [59, 'm-low'],
    [0, 'm-low']
  ])('marksClass(%i) = %s', (marks, expected) => {
    expect(marksClass(marks)).toBe(expected);
  });

  test.each([
    [{ name: '', course: 'C', marks: '5' }, /name/i],
    [{ name: 'N', course: ' ', marks: '5' }, /course/i],
    [{ name: 'N', course: 'C', marks: '' }, /number/i],
    [{ name: 'N', course: 'C', marks: '101' }, /between 0 and 100/i],
    [{ name: 'N', course: 'C', marks: '-1' }, /between 0 and 100/i],
    [{ name: 'N', course: 'C', marks: '5.5' }, /whole number/i]
  ])('validateStudent rejects %p', (form, expected) => {
    expect(validateStudent(form)).toMatch(expected);
  });

  test('validateStudent accepts a valid form', () => {
    expect(validateStudent({ name: 'N', course: 'C', marks: '100' })).toBeNull();
  });
});

describe('StudentsPage - loading and searching', () => {
  test('loads and lists the students with a count', async () => {
    render(<StudentsPage session={teacher} />);

    expect(await screen.findAllByTestId('student-row')).toHaveLength(3);
    expect(screen.getByTestId('student-count')).toHaveTextContent('3');
    expect(screen.getByText('Asha Raman')).toBeInTheDocument();
  });

  test('shows an error when the records cannot be loaded', async () => {
    studentApi.getStudents.mockRejectedValue({ request: {} });
    render(<StudentsPage session={teacher} />);

    expect(await screen.findByTestId('students-error')).toHaveTextContent(/cannot reach the server/i);
  });

  test('search filters by name or course', async () => {
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.type(screen.getByTestId('student-search'), 'cloud');

    const rows = screen.getAllByTestId('student-row');
    expect(rows).toHaveLength(1);
    expect(rows[0]).toHaveTextContent('Karthik S');
  });

  test('search with no match shows a friendly message', async () => {
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.type(screen.getByTestId('student-search'), 'zzzz');

    expect(screen.queryAllByTestId('student-row')).toHaveLength(0);
    expect(screen.getByText(/no students match/i)).toBeInTheDocument();
  });
});

describe('StudentsPage - Student role (read only)', () => {
  test('shows the records and the read-only notice but no edit controls', async () => {
    render(<StudentsPage session={student} />);

    expect(await screen.findAllByTestId('student-row')).toHaveLength(3);
    expect(screen.getByTestId('readonly-notice')).toHaveTextContent(/view records but not change them/i);
    expect(screen.queryByTestId('student-form')).not.toBeInTheDocument();
    expect(screen.queryByTestId('edit-btn-1')).not.toBeInTheDocument();
    expect(screen.queryByTestId('delete-btn-1')).not.toBeInTheDocument();
  });
});

describe('StudentsPage - Teacher role (full CRUD)', () => {
  test('shows the form and per-row Edit/Delete buttons, and no read-only notice', async () => {
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    expect(screen.getByTestId('student-form')).toBeInTheDocument();
    expect(screen.getByTestId('edit-btn-1')).toBeInTheDocument();
    expect(screen.getByTestId('delete-btn-3')).toBeInTheDocument();
    expect(screen.queryByTestId('readonly-notice')).not.toBeInTheDocument();
  });

  test('CREATE: sends the new student to the API and reloads the list', async () => {
    studentApi.createStudent.mockResolvedValue({ id: 4 });
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.type(screen.getByTestId('student-name-input'), '  Priya Nair ');
    await userEvent.type(screen.getByTestId('student-course-input'), 'AI');
    await userEvent.type(screen.getByTestId('student-marks-input'), '88');
    await userEvent.click(screen.getByTestId('student-save-btn'));

    await waitFor(() => expect(studentApi.createStudent).toHaveBeenCalledWith({ name: 'Priya Nair', course: 'AI', marks: 88 }));
    await waitFor(() => expect(studentApi.getStudents).toHaveBeenCalledTimes(2));
    expect(screen.getByTestId('student-name-input')).toHaveValue('');
  });

  test('CREATE: invalid marks are blocked before calling the API', async () => {
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.type(screen.getByTestId('student-name-input'), 'X');
    await userEvent.type(screen.getByTestId('student-course-input'), 'Y');
    await userEvent.type(screen.getByTestId('student-marks-input'), '150');
    await userEvent.click(screen.getByTestId('student-save-btn'));

    expect(screen.getByTestId('students-error')).toHaveTextContent(/between 0 and 100/i);
    expect(studentApi.createStudent).not.toHaveBeenCalled();
  });

  test('UPDATE: Edit fills the form, saving calls updateStudent with the id', async () => {
    studentApi.updateStudent.mockResolvedValue({});
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.click(screen.getByTestId('edit-btn-2'));

    expect(screen.getByTestId('student-name-input')).toHaveValue('Karthik S');
    expect(screen.getByTestId('student-save-btn')).toHaveTextContent('Update');

    await userEvent.clear(screen.getByTestId('student-marks-input'));
    await userEvent.type(screen.getByTestId('student-marks-input'), '80');
    await userEvent.click(screen.getByTestId('student-save-btn'));

    await waitFor(() =>
      expect(studentApi.updateStudent).toHaveBeenCalledWith(2, { name: 'Karthik S', course: 'Cloud Computing', marks: 80 })
    );
  });

  test('Cancel leaves edit mode and clears the form', async () => {
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.click(screen.getByTestId('edit-btn-1'));
    await userEvent.click(screen.getByTestId('student-cancel-btn'));

    expect(screen.getByTestId('student-name-input')).toHaveValue('');
    expect(screen.getByTestId('student-save-btn')).toHaveTextContent('Add');
  });

  test('DELETE: confirmed delete calls the API', async () => {
    studentApi.deleteStudent.mockResolvedValue();
    jest.spyOn(window, 'confirm').mockReturnValue(true);
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.click(screen.getByTestId('delete-btn-3'));

    await waitFor(() => expect(studentApi.deleteStudent).toHaveBeenCalledWith(3));
    expect(window.confirm).toHaveBeenCalledWith('Delete Meena Iyer?');
  });

  test('DELETE: cancelling the confirmation does nothing', async () => {
    jest.spyOn(window, 'confirm').mockReturnValue(false);
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.click(screen.getByTestId('delete-btn-3'));

    expect(studentApi.deleteStudent).not.toHaveBeenCalled();
  });

  test('shows the API error when saving fails', async () => {
    studentApi.createStudent.mockRejectedValue({ response: { status: 500, data: { message: 'Database error.' } } });
    render(<StudentsPage session={teacher} />);
    await screen.findAllByTestId('student-row');

    await userEvent.type(screen.getByTestId('student-name-input'), 'A');
    await userEvent.type(screen.getByTestId('student-course-input'), 'B');
    await userEvent.type(screen.getByTestId('student-marks-input'), '10');
    await userEvent.click(screen.getByTestId('student-save-btn'));

    expect(await screen.findByTestId('students-error')).toHaveTextContent('Database error.');
  });

  test('each row shows the marks badge with the right colour class', async () => {
    render(<StudentsPage session={teacher} />);
    const rows = await screen.findAllByTestId('student-row');

    expect(within(rows[0]).getByText('92')).toHaveClass('m-high');
    expect(within(rows[1]).getByText('71')).toHaveClass('m-mid');
    expect(within(rows[2]).getByText('45')).toHaveClass('m-low');
  });
});
