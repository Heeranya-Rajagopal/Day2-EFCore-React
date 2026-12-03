import client from './client';

export async function getStudents() {
  const response = await client.get('/students');
  return response.data;
}

export async function createStudent(student) {
  const response = await client.post('/students', student);
  return response.data;
}

export async function updateStudent(id, student) {
  const response = await client.put(`/students/${id}`, student);
  return response.data;
}

export async function deleteStudent(id) {
  await client.delete(`/students/${id}`);
}
