import { useCallback, useEffect, useState } from 'react';
import * as studentApi from '../api/studentApi';
import { getErrorMessage } from '../api/errors';

const emptyForm = { id: null, name: '', course: '', marks: '' };

export function marksClass(marks) {
  if (marks >= 85) return 'm-high';
  if (marks >= 60) return 'm-mid';
  return 'm-low';
}

export function validateStudent(form) {
  if (!form.name.trim()) return 'Name is required.';
  if (!form.course.trim()) return 'Course is required.';
  if (form.marks === '' || Number.isNaN(Number(form.marks))) return 'Marks must be a number.';
  const marks = Number(form.marks);
  if (!Number.isInteger(marks) || marks < 0 || marks > 100) return 'Marks must be a whole number between 0 and 100.';
  return null;
}

export default function StudentsPage({ session }) {
  const canEdit = session.role === 'Teacher';

  const [students, setStudents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [search, setSearch] = useState('');
  const [form, setForm] = useState(emptyForm);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      setStudents(await studentApi.getStudents());
      setError('');
    } catch (err) {
      setError(getErrorMessage(err, 'Could not load the student records.'));
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const term = search.trim().toLowerCase();
  const visible = term
    ? students.filter((s) => s.name.toLowerCase().includes(term) || s.course.toLowerCase().includes(term))
    : students;

  async function handleSave(event) {
    event.preventDefault();
    setError('');

    const problem = validateStudent(form);
    if (problem) {
      setError(problem);
      return;
    }

    const payload = { name: form.name.trim(), course: form.course.trim(), marks: Number(form.marks) };
    setBusy(true);
    try {
      if (form.id) {
        await studentApi.updateStudent(form.id, payload);
      } else {
        await studentApi.createStudent(payload);
      }
      setForm(emptyForm);
      await load();
    } catch (err) {
      setError(getErrorMessage(err, 'Could not save the student.'));
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete(student) {
    if (!window.confirm(`Delete ${student.name}?`)) {
      return;
    }
    setError('');
    try {
      await studentApi.deleteStudent(student.id);
      if (form.id === student.id) {
        setForm(emptyForm);
      }
      await load();
    } catch (err) {
      setError(getErrorMessage(err, 'Could not delete the student.'));
    }
  }

  function handleEdit(student) {
    setError('');
    setForm({ id: student.id, name: student.name, course: student.course, marks: String(student.marks) });
    window.scrollTo?.({ top: 0, behavior: 'smooth' });
  }

  const setField = (field) => (event) => setForm({ ...form, [field]: event.target.value });

  return (
    <section>
      {!canEdit && (
        <p className="alert alert-info" data-testid="readonly-notice">
          You are logged in as a Student: you can view records but not change them.
        </p>
      )}
      {error && <p className="alert alert-error" data-testid="students-error">{error}</p>}

      {canEdit && (
        <div className="card">
          <h2>{form.id ? 'Edit student' : 'Add a student'}</h2>
          <p className="subtitle">
            {form.id ? 'Change the details and press Update.' : 'Fill in the details and press Add.'}
          </p>
          <form className="inline-form" onSubmit={handleSave} noValidate data-testid="student-form">
            <div>
              <label htmlFor="student-name">Name</label>
              <input
                id="student-name"
                type="text"
                maxLength={100}
                placeholder="Student name"
                data-testid="student-name-input"
                value={form.name}
                onChange={setField('name')}
              />
            </div>
            <div>
              <label htmlFor="student-course">Course</label>
              <input
                id="student-course"
                type="text"
                maxLength={100}
                placeholder="Course"
                data-testid="student-course-input"
                value={form.course}
                onChange={setField('course')}
              />
            </div>
            <div>
              <label htmlFor="student-marks">Marks</label>
              <input
                id="student-marks"
                type="number"
                min="0"
                max="100"
                placeholder="0 - 100"
                data-testid="student-marks-input"
                value={form.marks}
                onChange={setField('marks')}
              />
            </div>
            <div className="actions">
              <button className="btn" type="submit" disabled={busy} data-testid="student-save-btn">
                {form.id ? 'Update' : 'Add'}
              </button>
              {form.id && (
                <button
                  className="btn btn-grey"
                  type="button"
                  data-testid="student-cancel-btn"
                  onClick={() => setForm(emptyForm)}
                >
                  Cancel
                </button>
              )}
            </div>
          </form>
        </div>
      )}

      <div className="card">
        <div className="card-head">
          <h2>
            Student records <span className="count-pill" data-testid="student-count">{students.length}</span>
          </h2>
          <input
            className="search"
            type="search"
            placeholder="Search by name or course..."
            data-testid="student-search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>

        {loading && <p className="empty" data-testid="students-loading">Loading...</p>}
        {!loading && students.length === 0 && <p className="empty">No records yet.</p>}

        {students.length > 0 && (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>#</th>
                  <th>Name</th>
                  <th>Course</th>
                  <th>Marks</th>
                  {canEdit && <th>Actions</th>}
                </tr>
              </thead>
              <tbody>
                {visible.map((s) => (
                  <tr key={s.id} data-testid="student-row">
                    <td>{s.id}</td>
                    <td>
                      <div className="person">
                        <span className="avatar">{s.name.charAt(0).toUpperCase()}</span>
                        <span>{s.name}</span>
                      </div>
                    </td>
                    <td>{s.course}</td>
                    <td>
                      <span className={`marks ${marksClass(s.marks)}`}>{s.marks}</span>
                    </td>
                    {canEdit && (
                      <td>
                        <div className="actions">
                          <button
                            type="button"
                            className="btn btn-small"
                            data-testid={`edit-btn-${s.id}`}
                            onClick={() => handleEdit(s)}
                          >
                            Edit
                          </button>
                          <button
                            type="button"
                            className="btn btn-small btn-danger"
                            data-testid={`delete-btn-${s.id}`}
                            onClick={() => handleDelete(s)}
                          >
                            Delete
                          </button>
                        </div>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
        {students.length > 0 && visible.length === 0 && (
          <p className="empty">No students match "{search}".</p>
        )}
      </div>
    </section>
  );
}
