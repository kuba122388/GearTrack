class UserEntity {
  const UserEntity({
    required this.id,
    required this.email,
    required this.firstName,
    required this.lastName,
    this.city,
  });

  final String id;
  final String email;
  final String firstName;
  final String lastName;
  final String? city;

  String get fullName => '$firstName $lastName';
}